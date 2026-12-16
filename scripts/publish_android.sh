dotnet publish '../src/ChronoRover.Android/ChronoRover.Android.csproj' \
-o '../binaries' \
-c 'Release' \
-r 'android-arm64' \
-v 'normal' \
-p:AndroidKeyStore=False \
-p:ApplicationVersion='10000' \
-p:ApplicationDisplayVersion='1.0.0' \
-p:AndroidPackageFormat='apk' \
-p:ContinuousIntegrationBuild=False
