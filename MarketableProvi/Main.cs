using BepInEx;
using RoR2;
using RoR2.ContentManagement;
using System.Diagnostics;
using System.IO;
using UnityEngine;
using UnityEngine.AddressableAssets;

namespace MarketableProvi
{
  [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
  public class Main : BaseUnityPlugin
  {
    public const string PluginGUID = PluginAuthor + "." + PluginName;
    public const string PluginAuthor = "Nuxlar";
    public const string PluginName = "MarketableProvi";
    public const string PluginVersion = "1.0.0";

    internal static Main Instance { get; private set; }
    public static string PluginDirectory { get; private set; }

    public void Awake()
    {
      Instance = this;

      Log.Init(Logger);
      LoadAssets();
    }

    private static void LoadAssets()
    {
      AssetReferenceT<Sprite> spriteRef = new AssetReferenceT<Sprite>(RoR2BepInExPack.GameAssetPaths.Version_1_35_0.RoR2_DLC3_Parry.texParryIcon_png_df3b5f07);
      AssetReferenceT<Texture2D> texRef = new AssetReferenceT<Texture2D>(RoR2BepInExPack.GameAssetPaths.Version_1_35_0.RoR2_DLC3_Parry.texParryDiffuse_png);
      AssetReferenceT<Material> matRef = new AssetReferenceT<Material>(RoR2BepInExPack.GameAssetPaths.Version_1_35_0.RoR2_DLC3_Parry.matParry_mat);
      AssetReferenceT<EquipmentDef> equipRef = new AssetReferenceT<EquipmentDef>(RoR2BepInExPack.GameAssetPaths.Version_1_35_0.RoR2_DLC3_Parry.Parry_asset);
      AssetReferenceT<GameObject> pickupRef = new AssetReferenceT<GameObject>(RoR2BepInExPack.GameAssetPaths.Version_1_35_0.RoR2_DLC3_Parry.PickupParry_prefab);
      AssetReferenceT<GameObject> displayRef = new AssetReferenceT<GameObject>(RoR2BepInExPack.GameAssetPaths.Version_1_35_0.RoR2_DLC3_Parry.ParryDisplay_prefab);

      Texture2D proviTexture = AssetAsyncReferenceManager<Texture2D>.LoadAsset(texRef).WaitForCompletion();
      Sprite proviSprite = AssetAsyncReferenceManager<Sprite>.LoadAsset(spriteRef).WaitForCompletion();
      AssetAsyncReferenceManager<Material>.LoadAsset(matRef).Completed += (x) =>
      {
        Material proviMat = x.Result;
        proviMat.mainTexture = proviTexture;
      };
      AssetAsyncReferenceManager<EquipmentDef>.LoadAsset(equipRef).Completed += (x) =>
      {
        EquipmentDef equipDef = x.Result;
        equipDef.pickupIconSprite = proviSprite;
      };
      AssetAsyncReferenceManager<GameObject>.LoadAsset(pickupRef).Completed += (x) =>
      {
        GameObject provi = x.Result;
        provi.transform.Find("mdlParry/Rubble").gameObject.SetActive(false);
      };
      AssetAsyncReferenceManager<GameObject>.LoadAsset(displayRef).Completed += (x) =>
      {
        GameObject provi = x.Result;
        provi.transform.Find("mdlParry/Rubble").gameObject.SetActive(false);
      };
    }
  }
}