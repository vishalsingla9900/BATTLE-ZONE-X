using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Networking;
namespace BattleZone.Backend {
[Serializable] public class GuestSessionRequest { public string guestId; public string displayName; }
[Serializable] public class GuestPlayer { public string player_id; public string guest_id; public string display_name; public int level; public int xp; }
[Serializable] public class GuestSessionResponse { public GuestPlayer player; public string accessToken; public int expiresIn; }
public sealed class GuestSessionClient:MonoBehaviour {
[SerializeField] private string apiBaseUrl="https://battle-zone-api.vishal1604422.workers.dev";
[SerializeField] private string displayName="Guest";
public GuestPlayer CurrentPlayer{get;private set;} private string accessToken;
public string AccessToken=>accessToken;
public IEnumerator LoginAsGuest(Action<bool,string> completed){
string guestId=PlayerPrefs.GetString("bzx_guest_id",string.Empty);if(string.IsNullOrEmpty(guestId)){guestId=Guid.NewGuid().ToString("N");PlayerPrefs.SetString("bzx_guest_id",guestId);PlayerPrefs.Save();}
var body=JsonUtility.ToJson(new GuestSessionRequest{guestId=guestId,displayName=displayName});
using(var request=new UnityWebRequest(apiBaseUrl.TrimEnd('/')+"/api/guest/session","POST")){
byte[] bytes=System.Text.Encoding.UTF8.GetBytes(body);request.uploadHandler=new UploadHandlerRaw(bytes);request.downloadHandler=new DownloadHandlerBuffer();request.SetRequestHeader("Content-Type","application/json");
yield return request.SendWebRequest();if(request.result!=UnityWebRequest.Result.Success){completed?.Invoke(false,"Guest login failed: "+request.responseCode);yield break;}
GuestSessionResponse response;try{response=JsonUtility.FromJson<GuestSessionResponse>(request.downloadHandler.text);}catch{completed?.Invoke(false,"Invalid guest login response");yield break;}
if(response==null||response.player==null||string.IsNullOrEmpty(response.accessToken)){completed?.Invoke(false,"Guest login response is incomplete");yield break;}
CurrentPlayer=response.player;accessToken=response.accessToken;completed?.Invoke(true,"Welcome "+CurrentPlayer.display_name);
}}
}
}
