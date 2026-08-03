using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using DLSv2.Core;
using DLSv2.Threads;
using DLSv2.UI;
using DLSv2.Utils;
using Rage;
using Rage.Attributes;

[assembly: Plugin("Dynamic Lighting System v2", Description = "Better ELS but for default lighting", Author = "TheMaybeast", PrefersSingleInstance = true, ShouldTickInPauseMenu = true, SupportUrl = "https://discord.gg/HUcXxkq")]

namespace DLSv2
{
	internal class Entrypoint
	{
		public static Dictionary<Vehicle, ManagedVehicle> ManagedVehicles = new Dictionary<Vehicle, ManagedVehicle>();
		public static Dictionary<Model, DLSModel> DLSModels = new Dictionary<Model, DLSModel>();
		public static List<EmergencyLighting> ELAvailablePool = new List<EmergencyLighting>();
		public static Dictionary<uint, EmergencyLighting> ELUsedPool = new Dictionary<uint, EmergencyLighting>();

		public static void Main()
		{
			FileVersionInfo rphVersion = FileVersionInfo.GetVersionInfo("ragepluginhook.exe");
			("Detected RPH " + rphVersion.FileVersion).ToLog();
			if (rphVersion.FileMinorPart < 78)
			{
				"RPH 78+ is required but not found".ToLog(LogLevel.FATAL);
				Game.DisplayNotification("~y~Unable to load DLSv2~w~\nRagePluginHook version ~b~78~w~ or later is required, you are on version ~b~" + rphVersion.FileMinorPart);
				return;
			}

			AssemblyName pluginInfo = Assembly.GetExecutingAssembly().GetName();
			UiInstallation.ValidateRageNativeUi();
			UiInstallation.ValidateUiFiles();
			new Memory();
			new Settings();

			"Loading: DLS - GameTime Cache Thread".ToLog();
			GameFiber.StartNew(CachedGameTime.Process, "DLS - GameTime Cache");
			"Loaded: DLS - GameTime Cache Thread".ToLog();

			DLSModels = Loaders.ParseVCFs();

			"Loading: DLS - Control Manager".ToLog();
			GameFiber.StartNew(ControlsManager.Process, "DLS - Control Manager");
			"Loaded: DLS - Control Manager".ToLog();

			"Loading: DLS - Player Controller".ToLog();
			GameFiber.StartNew(PlayerManager.MainLoop, "DLS - Player Controller");
			"Loaded: DLS - Player Controller".ToLog();

			"Loading: DLS - AI Manager".ToLog();
			GameFiber.StartNew(AiManager.ScanProcess, "DLS - AI Manager Scan");
			"Loaded: DLS - AI Manager".ToLog();

			"Loading: DLS - Vehicle Manager".ToLog();
			GameFiber.StartNew(VehicleManager.Process, "DLS - Vehicle Manager");
			"Loaded: DLS - Vehicle Manager".ToLog();

			if (Settings.EXTRAPATCH)
			{
				bool patched = ExtraRepairPatch.Patch();
				(patched ? "Patched extra repair" : "Failed to patch extra repair").ToLog(patched ? LogLevel.INFO : LogLevel.ERROR);
			}

			Game.LogTrivial("LOADED DLS v" + pluginInfo.Version);
		}

		private static void OnUnload(bool isTerminating)
		{
			"Unloading DLS".ToLog();
			DlsControllerHud.Shutdown();
			if (ManagedVehicles.Count > 0)
			{
				"Refreshing managed vehicles".ToLog();
				foreach (ManagedVehicle managedVehicle in ManagedVehicles.Values)
				{
					if (managedVehicle.Vehicle)
					{
						foreach (KeyValuePair<int, bool> extra in managedVehicle.ManagedExtras.OrderByDescending((e) => e.Value))
						{
							managedVehicle.Vehicle.SetExtra(extra.Key, extra.Value);
						}
						foreach (KeyValuePair<int, int> paint in managedVehicle.ManagedPaint)
						{
							managedVehicle.Vehicle.SetPaint(paint.Key, paint.Value);
						}
						managedVehicle.Vehicle.IndicatorLightsStatus = VehicleIndicatorLightsStatus.Off;
						managedVehicle.Vehicle.EmergencyLightingOverride = managedVehicle.Vehicle.DefaultEmergencyLighting;
						managedVehicle.Vehicle.IsSirenSilent = false;
						managedVehicle.Vehicle.EnableSirenSounds();

						foreach (int soundId in managedVehicle.SoundIds.Values)
						{
							Audio.StopSound(soundId);
						}
						("Refreshed " + managedVehicle.Vehicle.Handle).ToLog();
					}
					else
					{
						"Vehicle does not exist anymore!".ToLog();
					}
				}
				"Refreshed managed vehicles".ToLog();
			}

			bool removedExtraPatch = ExtraRepairPatch.Remove();
			(removedExtraPatch ? "Removed patch extra repair" : "Failed to remove patch extra repair").ToLog(removedExtraPatch ? LogLevel.INFO : LogLevel.ERROR);
			Log.Terminate();
		}
	}
}
