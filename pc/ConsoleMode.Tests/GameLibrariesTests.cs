using ConsoleMode.Core;

namespace ConsoleMode.Tests;

public class GameLibrariesTests
{
    [Theory]
    [InlineData(@"D:\SteamLibrary\steamapps\common\The Last of Us Part I\tlou-i.exe")]
    [InlineData(@"C:\Program Files (x86)\Steam\steamapps\common\Portal 2\portal2.exe")]
    [InlineData(@"C:\Program Files\Epic Games\Fortnite\FortniteGame\Binaries\Win64\FortniteClient-Win64-Shipping.exe")]
    [InlineData(@"C:\GOG Games\The Witcher 3 Wild Hunt\bin\x64\witcher3.exe")]
    [InlineData(@"C:\Program Files (x86)\GOG Galaxy\Games\Cyberpunk 2077\bin\x64\Cyberpunk2077.exe")]
    [InlineData(@"C:\XboxGames\Halo Infinite\Content\HaloInfinite.exe")]
    [InlineData(@"C:\Program Files\EA Games\Battlefield 2042\BF2042.exe")]
    [InlineData(@"C:\Program Files (x86)\Ubisoft\Ubisoft Game Launcher\games\Assassin's Creed Valhalla\ACValhalla.exe")]
    public void AProgramInsideAStoreLibraryIsAGame(string path) => Assert.True(GameLibraries.Contains(path));

    [Fact]
    public void EveryLibraryFolderIsRecognised()
    {
        foreach (var folder in GameLibraries.Folders)
        {
            Assert.True(GameLibraries.Contains($@"E:{folder}Some Game\game.exe"), folder);
        }
    }

    [Theory]
    [InlineData(@"D:\STEAMLIBRARY\STEAMAPPS\COMMON\THE LAST OF US PART I\TLOU-I.EXE")]
    [InlineData(@"c:\program files\epic games\fortnite\fortnite.exe")]
    [InlineData(@"C:\Program Files (x86)\Ubisoft\ubisoft game LAUNCHER\Games\AC\ac.exe")]
    public void TheFolderIsMatchedRegardlessOfCase(string path) => Assert.True(GameLibraries.Contains(path));

    [Theory]
    [InlineData("D:/SteamLibrary/steamapps/common/The Last of Us Part I/tlou-i.exe")]
    [InlineData(@"C:/Program Files (x86)/GOG Galaxy\Games/Cyberpunk 2077/Cyberpunk2077.exe")]
    public void ForwardSlashesAreAcceptedAsSeparators(string path) => Assert.True(GameLibraries.Contains(path));

    [Theory]
    [InlineData(@"C:\Program Files\WindowsApps\SpotifyAB.SpotifyMusic_1.2.3.0_x64__zpdnekdrzrea0\Spotify.exe")]
    [InlineData(@"C:\Program Files\WindowsApps\Microsoft.HaloInfinite_1.0.0.0_x64__8wekyb3d8bbwe\HaloInfinite.exe")]
    public void StoreAppsInWindowsAppsAreNotGames(string path) => Assert.False(GameLibraries.Contains(path));

    [Theory]
    [InlineData(@"C:\Program Files\Spotify\Spotify.exe")]
    [InlineData(@"C:\Program Files (x86)\GOG Galaxy\GalaxyClient.exe")]
    [InlineData(@"C:\Program Files (x86)\Steam\steam.exe")]
    [InlineData(@"C:\Windows\System32\notepad.exe")]
    public void ProgramsOutsideTheLibrariesAreNotGames(string path) => Assert.False(GameLibraries.Contains(path));

    [Fact]
    public void AFolderThatOnlyStartsLikeALibraryIsNotOne() =>
        Assert.False(GameLibraries.Contains(@"D:\SteamLibrary\steamapps\commonfoo\x.exe"));

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    public void AnUnknownPathIsNotAGame(string? path) => Assert.False(GameLibraries.Contains(path));
}
