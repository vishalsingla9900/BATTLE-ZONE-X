using UnityEngine;
namespace BattleZone.Boot {
[CreateAssetMenu(menuName="BATTLE-ZONE-X/Google Sign-In Configuration")]
public sealed class GoogleSignInAvailability:ScriptableObject {
[Tooltip("Android OAuth client ID from the Google Cloud project. Leave empty until Android package and SHA-1 are registered.")]
[SerializeField] private string androidClientId;
public bool IsConfigured => !string.IsNullOrWhiteSpace(androidClientId) && androidClientId.EndsWith(".apps.googleusercontent.com");
public string AndroidClientId => androidClientId;
}
}
