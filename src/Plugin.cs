global using LizardTemplate.Lizards;
using BepInEx;
using BepInEx.Logging;
using Fisobs.Core;
using SpitBlackMold;
using System.Security.Permissions;
using UnityEngine;

// Allows access to private members (thanks mod template, i would have forgotten this)
#pragma warning disable CS0618
[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]
#pragma warning restore CS0618

namespace LizardTemplate;

// don't remove any of this, but put additional hooks as needed (not for lizards, those are handled in LizardHooks.cs)
[BepInPlugin("seko.tarlizz", "Tar lizard", "0.2.0"), BepInDependency("io.github.dual.fisobs")]
sealed class Plugin : BaseUnityPlugin
{
    public static new ManualLogSource Logger;
    bool IsInit;

    public void OnEnable()
    {
        Logger = base.Logger;
        
        // this registers the lizard ingame
        On.RainWorld.OnModsInit += OnModsInit;
        Content.Register(new TarLizardCritob());

    }

    private void OnModsInit(On.RainWorld.orig_OnModsInit orig, RainWorld self)
    {
        orig(self);

        if (IsInit) return;
        IsInit = true;

        BlackMoldHooks.Init();

        On.LizardBreeds.BreedTemplate_Type_CreatureTemplate_CreatureTemplate_CreatureTemplate_CreatureTemplate += On_LizardBreeds_BreedTemplate_Type_CreatureTemplate_CreatureTemplate_CreatureTemplate_CreatureTemplate;
        On.LizardVoice.GetMyVoiceTrigger += On_LizardVoice_GetMyVoiceTrigger;
        LoadResources();

        // Initialize assets, your mod config, and anything that uses RainWorld here (thanks mod template)
        Logger.LogDebug("Hello world!");
    }



    private void LoadResources()
    {
        Logger.LogInfo("Loading atlases...");

        try
        {
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead0.0");
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead0.1");
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead0.2");
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead1.0");
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead1.1");
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead1.2");
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead2.0");
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead2.1");
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead2.2");
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead3.0");
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead3.1");
            Futile.atlasManager.LoadAtlas("atlases/TarLizardHead3.2");
            

            UnityEngine.Debug.Log("Tar Lizard: Loaded Atlases");    
            Logger.LogDebug("Tar Lizard: Loaded Atlases");

        
        }
        catch (System.Exception e)
        {
            Logger.LogError("Failed to load tarlizard atlas and register!");
            Logger.LogError(e.ToString());
        }
    }
}
