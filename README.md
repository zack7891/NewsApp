# NewsApp

Xamarin.Forms news reader (Shell navigation, Autofac for dependency injection, NewsAPI.org for articles). Projects: `NewsApp` (shared code, netstandard2.0), `NewsApp.Android` and `NewsApp.iOS`.

## How to build and run

Not verified: the app cannot be compiled or run in the Linux sandbox. Xamarin.Forms needs Visual Studio (Windows, with the Mobile development with .NET workload) or Visual Studio for Mac, and iOS also needs macOS. The steps below are the intended steps and were not executed.

1. Open `NewsApp.sln` in Visual Studio.
2. Restore NuGet packages (Autofac 5.2.0, Newtonsoft.Json 12.0.3, PropertyChanged.Fody 3.2.9, Xamarin.Forms 4.8.0.1364, Xamarin.Essentials 1.5.3.2).
3. Set `NewsApp.Android` as the startup project and run it on an Android emulator or device (minimum API 21, target API 28).
4. For iOS, build `NewsApp.iOS` on a Mac.

Static checks performed (verified): every `.xaml`, `.csproj`, `.xml` and `.plist` file in the repo parses as well-formed XML. The shared `NewsApp` C# code was checked with the C# 8 language version against netstandard reference assemblies. It has no syntax errors and no `System.Web` references. The remaining errors all come from Xamarin.Forms, Autofac and Newtonsoft types that are not available in this sandbox, so the code is not confirmed to compile.

Not verified:
- Full compile of the shared project and both platform projects (needs Xamarin.Forms and the Android/iOS SDKs).
- XAML compilation (`x:Class` values were checked by reading, and two were corrected).
- Runtime behavior: NewsAPI calls, dependency injection resolution, Shell navigation, and layout on a device.
- Android `Resources/layout/Tabbar.xml` and `Toolbar.xml` use `android.support.*` class names, which may need to be AndroidX names for Xamarin.Forms 4.8.
- iOS icons: the `Font Awesome 5 Free` font is not bundled in the iOS project or listed in `Info.plist` (`UIAppFonts`).

API key: copy `NewsApp/NewsApp/NewsApp/Settings.Local.cs.example` to `Settings.Local.cs` in the same folder and put your NewsAPI key in it. Git ignores that file. Without it the app builds, but requests go out with an empty key. An older key is still in this repo's history, so it has to be revoked in the NewsAPI account.

## Web version

A browser version of NewsApp is available at https://zack7891.github.io/demos/news/

It shows Headlines, US and World tabs built from free public RSS feeds (BBC News and NPR), so no API key is needed. A scheduled GitHub Actions workflow in the zack7891.github.io repo refreshes the headlines every 2 hours.
