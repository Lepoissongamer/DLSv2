using System;
using System.Collections.Generic;
using Rage;

namespace DLSv2.Core
{
	// Token: 0x02000055 RID: 85
	public static class TextureHash
	{
		// Token: 0x06000201 RID: 513 RVA: 0x0000C240 File Offset: 0x0000A440
		static TextureHash()
		{
			foreach (string name in new string[]
			{
				"VehicleLight_car_oldsquare", "VehicleLight_car_standardmodern", "VehicleLight_car_standard70s", "VehicleLight_misc_searchlight", "VehicleLight_misc_squarelight", "VehicleLight_bicycle", "VehicleLight_car_LED1", "VehicleLight_car_LED2", "VehicleLight_bike_sport", "VehicleLight_bike_round",
				"VehicleLight_car_utility", "VehicleLight_car_antique", "VehicleLight_sirenlight"
			})
			{
				TextureHash.LightTextureHashes[Game.GetHashKey(name)] = name;
			}
		}

		// Token: 0x17000086 RID: 134
		// (get) Token: 0x06000202 RID: 514 RVA: 0x0000C2EE File Offset: 0x0000A4EE
		public static Dictionary<uint, string> LightTextureHashes { get; } = new Dictionary<uint, string>();

		// Token: 0x06000203 RID: 515 RVA: 0x0000C2F8 File Offset: 0x0000A4F8
		public static uint StringToHash(string textureName)
		{
			uint num;
			try
			{
				num = Convert.ToUInt32(textureName, 16);
			}
			catch (FormatException)
			{
				uint hash = Game.GetHashKey(textureName);
				if (!TextureHash.LightTextureHashes.ContainsKey(hash))
				{
					TextureHash.LightTextureHashes[hash] = textureName;
				}
				num = hash;
			}
			return num;
		}

		// Token: 0x06000204 RID: 516 RVA: 0x0000C348 File Offset: 0x0000A548
		public static string HashToString(uint textureHash)
		{
			string textureName;
			if (TextureHash.LightTextureHashes.TryGetValue(textureHash, out textureName))
			{
				return textureName;
			}
			return string.Format("0x{0:X8}", textureHash);
		}

		// Token: 0x04000151 RID: 337
		public const string defaultLightTexture = "VehicleLight_sirenlight";
	}
}
