//Emote_Alarm.cs
datablock ParticleData(ReviveParticle)
{
   dragCoefficient      = 5.0;
   gravityCoefficient   = 0.0;
   inheritedVelFactor   = 0.0;
   windCoefficient      = 0;
   constantAcceleration = 0.0;
   lifetimeMS           = 500;
   lifetimeVarianceMS   = 0;
   useInvAlpha          = true;
   textureName          = "./Revive";
   colors[0]     = "1 1 1 1";
   colors[1]     = "1 1 1 1";
   colors[2]     = "1 1 1 1";
   sizes[0]      = 0.9;
   sizes[1]      = 0.9;
   sizes[2]      = 0.9;
   times[0]      = 0.0;
   times[1]      = 0.2;
   times[2]      = 1.0;
};

datablock ParticleEmitterData(ReviveEmitter)
{
   ejectionPeriodMS = 100;
   periodVarianceMS = 0;
   ejectionVelocity = 0.0;
   ejectionOffset   = 1.8;
   velocityVariance = 0.0;
   thetaMin         = 0;
   thetaMax         = 0;
   phiReferenceVel  = 0;
   phiVariance      = 0;
   overrideAdvance = false;
   lifeTimeMS = 100;
   particles = "ReviveParticle";

   doFalloff = false; //if we do fall off with this emitter it ends up flickering, for most emitters you want this TRUE

   emitterNode = GenericEmitterNode;        //used when placed on a brick
   pointEmitterNode = TenthEmitterNode; //used when placed on a 1x1 brick

   uiName = "";
};

datablock ExplosionData(ReviveExplosion)
{
   lifeTimeMS = 1000;
   emitter[0] = ReviveEmitter;
};

//we cant spawn explosions, so this is a workaround for now
datablock ProjectileData(ReviveProjectile)
{
   explosion           = ReviveExplosion;

   armingDelay         = 0;
   lifetime            = 10;
   explodeOnDeath		= true;

   uiName = "";
};

//Revive but orange
datablock ParticleData(ReviveOrangeParticle : ReviveParticle)
{
   textureName          = "./ReviveOrange";
};

datablock ParticleEmitterData(ReviveOrangeEmitter : ReviveEmitter)
{
   particles = "ReviveOrangeParticle";
};

datablock ExplosionData(ReviveOrangeExplosion : ReviveEmitter)
{
   emitter[0] = ReviveOrangeEmitter;
};

//we cant spawn explosions, so this is a workaround for now
datablock ProjectileData(ReviveOrangeProjectile : ReviveProjectile)
{
   explosion           = ReviveOrangeExplosion;
};

//Revive but red
datablock ParticleData(ReviveRedParticle : ReviveParticle)
{
   textureName          = "./ReviveRed";
};

datablock ParticleEmitterData(ReviveRedEmitter : ReviveEmitter)
{
   particles = "ReviveRedParticle";
};

datablock ExplosionData(ReviveRedExplosion : ReviveEmitter)
{
   emitter[0] = ReviveRedEmitter;
};

//we cant spawn explosions, so this is a workaround for now
datablock ProjectileData(ReviveRedProjectile : ReviveProjectile)
{
   explosion           = ReviveRedExplosion;
};

//Revive but white
datablock ParticleData(ReviveWhiteParticle : ReviveParticle)
{
   textureName          = "./ReviveWhite";
};

datablock ParticleEmitterData(ReviveWhiteEmitter : ReviveEmitter)
{
   particles = "ReviveWhiteParticle";
};

datablock ExplosionData(ReviveWhiteExplosion : ReviveEmitter)
{
   emitter[0] = ReviveWhiteEmitter;
};

//we cant spawn explosions, so this is a workaround for now
datablock ProjectileData(ReviveWhiteProjectile : ReviveProjectile)
{
   explosion           = ReviveWhiteExplosion;
};
