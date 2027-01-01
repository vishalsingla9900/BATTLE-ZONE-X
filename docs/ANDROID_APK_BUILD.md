# Android APK build

The repository includes a manual GitHub Actions workflow at **Actions → Build Android APK → Run workflow**.

## Required setup
The workflow uses Unity GameCI and requires a valid Unity license file stored as a repository Actions secret named `UNITY_LICENSE`. Add the license through **Settings → Secrets and variables → Actions**. Do not commit the license file or credentials into the repository.

## Output
After a successful run, download the `BATTLE-ZONE-X-Android-APK` artifact from that workflow run. The expected file is `BATTLE-ZONE-X.apk`.

## Important current limitation
This pipeline only packages the current prototype. It does not turn the project into a finished 50-player battle-royale game. The current startup flow, island, and lobby operator are blockout/prototype content; online multiplayer, complete gameplay, production assets, and Android device validation remain outstanding. The APK is only real after the Unity workflow succeeds.
