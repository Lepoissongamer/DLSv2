using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Xml.Serialization;
using DLSv2.Conditions;
using DLSv2.Core;
using Rage;

namespace DLSv2.Utils
{
	// Token: 0x02000021 RID: 33
	internal class Loaders
	{
		// Token: 0x060000B3 RID: 179 RVA: 0x000072A0 File Offset: 0x000054A0
		public static Dictionary<Model, DLSModel> ParseVCFs()
		{
			string text = "Plugins\\DLS\\XML\\";
			if (!Directory.Exists(text) || !Directory.EnumerateFiles(text, "*.xml").Any())
			{
				text = "Plugins\\DLS\\";
			}
			Dictionary<Model, DLSModel> registeredModels = new Dictionary<Model, DLSModel>();
			XmlAttributeOverrides attrOverrides = new XmlAttributeOverrides();
			GroupConditions.AddCustomAttributes(attrOverrides);
			XmlSerializer dlsSerializer = new XmlSerializer(typeof(DLSModel), attrOverrides);
			foreach (string file in Directory.EnumerateFiles(text, "*.xml"))
			{
				try
				{
					DLSModel dlsModel;
					using (StreamReader reader = new StreamReader(file))
					{
						dlsModel = (DLSModel)dlsSerializer.Deserialize(reader);
					}
					string name = Path.GetFileNameWithoutExtension(file);
					("Adding VCF: " + name).ToLog(LogLevel.INFO);
					if (string.IsNullOrEmpty(dlsModel.DefaultModeName) || !dlsModel.Modes.Any((LightMode x) => x.Name == dlsModel.DefaultModeName))
					{
						dlsModel.DefaultMode = new LightMode
						{
							Name = "DLS_DEFAULT_MODE",
							ApplyDefaultSirenSettings = true,
							Yield = new Yield
							{
								Enabled = true
							},
							Requirements = new AllCondition(new List<BaseCondition>
							{
								new VehicleOwnerCondition
								{
									IsPlayerVehicle = false
								}
							})
						};
						dlsModel.DefaultModeName = "DLS_DEFAULT_MODE";
						dlsModel.Modes.Insert(0, dlsModel.DefaultMode);
					}
					else
					{
						dlsModel.DefaultMode = dlsModel.Modes.First((LightMode m) => m.Name == dlsModel.DefaultModeName);
					}
					foreach (string vehicle in (from s in dlsModel.Vehicles.Split(new char[] { ',' })
						select s.Trim()).ToList<string>())
					{
						Model model = new Model(vehicle);
						DLSModel dlsmodel;
						if (!registeredModels.TryGetValue(model, out dlsmodel))
						{
							registeredModels.Add(model, dlsModel);
							SyncManager.AddSyncGroup(model, dlsModel.SyncGroup);
							SyncManager.AddDriftRange(model, dlsModel.DriftRange);
							("Added: " + vehicle + " from " + Path.GetFileName(file)).ToLog(LogLevel.INFO);
						}
						else
						{
							(model.ToString() + " conflicted when reading " + Path.GetFileName(file)).ToLog(LogLevel.ERROR);
						}
					}
					("Added VCF: " + name).ToLog(LogLevel.INFO);
				}
				catch (Exception e)
				{
					("Failed to import VCF (" + Path.GetFileName(file) + "): " + e.Message).ToLog(LogLevel.ERROR);
				}
			}
			return registeredModels;
		}
	}
}
