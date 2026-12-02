using Android.App;
using Android.Content.PM;
using System;
using System.Linq;

namespace Launcher;

internal static class GameApkTool
{
    public const string GamePlayStorePackageName = "com.chucklefish.stardewvalley";
    public const string GameGalaxyStorePackageName = "com.chucklefish.stardewvalleysamsung";
    static bool IsGameFromPlayStore = false;
    static bool IsGameFromGalaxyStore = false;
    static PackageInfo _currentPackageInfo;
    public static string GameInstalledFromStoreName => IsGameFromPlayStore ? "Play Store" : IsGameFromGalaxyStore ? "Galaxy Store" : "Unknown";

    //init at first SDK
    static GameApkTool()
    {
        Console.WriteLine("Initialize Stardew Apk Tool");
        var playStore = ApkTool.GetPackageInfo(GamePlayStorePackageName);
        var samsung = ApkTool.GetPackageInfo(GameGalaxyStorePackageName);

        if (samsung != null)
        {
            _currentPackageInfo = samsung;
            IsGameFromGalaxyStore = true;
            Console.WriteLine("Game Install From Galaxy Store");
        }
        else if (playStore != null)
        {
            _currentPackageInfo = playStore;
            IsGameFromPlayStore = true;
            Console.WriteLine("Game Install From Play Store");
        }
    }

    public static PackageInfo CurrentPackageInfo => _currentPackageInfo;

    public static bool IsInstalled
    {
        get
        {
            return CurrentPackageInfo != null;
        }
    }

    public static Android.Content.Context GetContext => Application.Context;
    public static string? BaseApkPath => CurrentPackageInfo?.ApplicationInfo?.PublicSourceDir;
    public static string? Arm64ApkPath
    {
        get
        {
            try
            {
                if (CurrentPackageInfo == null)
                    return null;

                var split = CurrentPackageInfo.ApplicationInfo?.SplitSourceDirs?.FirstOrDefault(path => path.Contains("split_config.arm64"));
                return split ?? BaseApkPath;
            }
            catch (Exception ex)
            {
                ErrorDialogTool.Show(ex, "Error try to get Arm64ApkPath");
                return BaseApkPath;
            }
        }
    }

    public static string? ContentApkPath
    {
        get
        {
            try
            {
                if (CurrentPackageInfo == null)
                    return null;

                var split = CurrentPackageInfo.ApplicationInfo?.SplitSourceDirs?.FirstOrDefault(path => path.Contains("split_content"));
                return split ?? BaseApkPath;
            }
            catch (Exception ex)
            {
                ErrorDialogTool.Show(ex, "Error try to get ContentApkPath");
                return BaseApkPath;
            }
        }
    }

    public static Version SupportMinimumGameVersion
    {
        get
        {
            return new(1, 6, 15, 3);
        }
    }

    public static Version CurrentGameVersion
    {
        get
        {
            if (CurrentPackageInfo is null)
                return new Version(0, 0, 0, 0);

            return Version.TryParse(CurrentPackageInfo.VersionName, out var version)
                ? version
                : new Version(0, 0, 0, 0);
        }
    }
    public static bool IsGameVersionSupport => CurrentGameVersion >= SupportMinimumGameVersion;
}
