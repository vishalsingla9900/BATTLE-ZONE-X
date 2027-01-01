using UnityEngine;
namespace BattleZone.Settings {
public enum GraphicsPreset { Smooth, Standard, Ultra, MaxShadows }
public sealed class GraphicsQualityPreset:MonoBehaviour {
[SerializeField] private int targetFrameRate=60;
public void Apply(GraphicsPreset preset){switch(preset){
case GraphicsPreset.Smooth: QualitySettings.SetQualityLevel(0,true);QualitySettings.shadows=ShadowQuality.HardOnly;QualitySettings.shadowResolution=ShadowResolution.Low;QualitySettings.antiAliasing=0;Application.targetFrameRate=30;break;
case GraphicsPreset.Standard: QualitySettings.SetQualityLevel(Mathf.Min(1,QualitySettings.names.Length-1),true);QualitySettings.shadows=ShadowQuality.HardOnly;QualitySettings.shadowResolution=ShadowResolution.Medium;QualitySettings.antiAliasing=2;Application.targetFrameRate=45;break;
case GraphicsPreset.Ultra: QualitySettings.SetQualityLevel(Mathf.Min(2,QualitySettings.names.Length-1),true);QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.High;QualitySettings.antiAliasing=4;Application.targetFrameRate=targetFrameRate;break;
case GraphicsPreset.MaxShadows: QualitySettings.SetQualityLevel(QualitySettings.names.Length-1,true);QualitySettings.shadows=ShadowQuality.All;QualitySettings.shadowResolution=ShadowResolution.VeryHigh;QualitySettings.antiAliasing=4;Application.targetFrameRate=targetFrameRate;break;
}}
}
}
