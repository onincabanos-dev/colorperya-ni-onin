# Build
1. Install Unity Hub, Unity 2022.3.62f2 or a later 2022.3 patch with Android Build Support, SDK/NDK and OpenJDK.
2. Open this folder. Accept the editor version prompt.
3. Window > General > Test Runner > EditMode > Run All.
4. Menu Build > Android APK. Output: Builds/ColorPerya.apk
5. Install: adb install Builds/ColorPerya.apk

## Phone only (GitHub Actions, untested)
1. Put this project at the root of a private GitHub repository, including .github/workflows/android.yml.
2. Add repository secrets UNITY_LICENSE, UNITY_EMAIL, UNITY_PASSWORD (see game.ci activation docs; getting the license file may need a computer).
3. Actions > Android > Run workflow, then download the ColorPerya-apk artifact.
