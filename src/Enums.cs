global using static LizardTemplate.Enums;
namespace LizardTemplate;

public class Enums
{
    public class CreatureTemplateType
    {
        // change TarLizard to your lizard's name
        public static CreatureTemplate.Type TarLizard = new(nameof(TarLizard), true);
        public void UnregisterValues()
        {
            if (TarLizard != null)
            {
                TarLizard.Unregister();
                TarLizard = null;
            }
        }
    }

    public class SandboxUnlockID
    {
        // same as above
        public static MultiplayerUnlocks.SandboxUnlockID TarLizard = new(nameof(TarLizard), true);

        public void UnregisterValues()
        {
            if (TarLizard != null)
            {
                TarLizard.Unregister();
                TarLizard = null;
            }
        }
    }
}
