using UnityEngine;
using Watcher;
using RWCustom;

namespace LizardTemplate.Lizards;

sealed class TarAI : LizardAI
{
    public TarAI(AbstractCreature creature, World world) : base(creature, world)
    {
        base.pathFinder.stepsPerFrame = 30;
        this.redSpitAI = new LizardAI.LizardSpitTracker(this);
		base.AddModule(this.redSpitAI);
    }

    public override void Update()
    {
        base.Update();
        if (this.redSpitAI.spitting)
		{
			this.lizard.EnterAnimation(Lizard.Animation.Spit, false);
		}
    }
}