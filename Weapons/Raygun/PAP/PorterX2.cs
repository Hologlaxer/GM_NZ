//Raygun
//By Aware14(coolbro) and Ghille(Ghilles the culbro for real)
//Herb Productions.inc
datablock ParticleData(PorterX2ExplosionParticle)
{
 dragCoefficient = 1;
 windCoefficient = 0;
 gravityCoefficient = 0;
 inheritedVelFactor = 0.2;
 constantAcceleration = 0;
 lifetimeMS = 750;
 lifetimeVarianceMS = 250;
 textureName = "base/data/particles/cloud";
 spinSpeed = 0;
 spinRandomMin = -1000;
 spinRandomMax = 1000;
 useInvAlpha = false;
 colors[0] = "0.9 0.0 0.1 0.4";
 colors[1] = "0.9 0.1 0.0 0.4";
 colors[2] = "0.9 0.1 0.0 0.0";
 sizes[0] = 2;
 sizes[1] = 0.20;
 sizes[2] = 0.20;
 times[0] = 0;
 times[1] = 0.2;
 times[2] = 1;
};

datablock ParticleEmitterData(PorterX2ExplosionEmitter)
{
 ejectionPeriodMS = 5;
 periodVarianceMS = 4;
 ejectionVelocity = 8;
 velocityVariance = 0.2;
 ejectionOffset = 1;
 thetaMin = 0;
 thetaMax = 180;
 phiReferenceVel = 720;
 phiVariance = 20;
 overrideAdvance = false;
 particles = "PorterX2ExplosionParticle";
};

datablock ExplosionData(PorterX2Explosion)
{
   //explosionShape = "";
   lifeTimeMS = 150;
   particleEmitter = PorterX2ExplosionEmitter;
   particleDensity = 5;
   particleRadius = 0.2;
   emitter[0] = PorterX2ExplosionEmitter;
   faceViewer     = true;
   explosionScale = "1 1 1";
   shakeCamera = false;
   camShakeFreq = "10.0 11.0 10.0";
   camShakeAmp = "1.0 1.0 1.0";
   camShakeDuration = 0.5;
   camShakeRadius = 10.0;
   // Dynamic light
   lightStartRadius = 0;
   lightEndRadius = 2;
   lightStartColor = "0.7 0.6 0.3";
   lightEndColor = "0 0 0";
   
   damageRadius = 2;
   radiusDamage = 200;
};


//Red
datablock ParticleData(PorterX2TrailParticle)
{
	dragCoefficient      = 3;
	gravityCoefficient   = -0.0;
	inheritedVelFactor   = 0.0;
	constantAcceleration = 0.0;
	lifetimeMS           = 300;
	lifetimeVarianceMS   = 55;
	textureName          = "base/data/particles/thinRing";
	spinSpeed		= 10.0;
	spinRandomMin		= -500.0;
	spinRandomMax		= 500.0;
	colors[0]     = "0.9 0.0 0.1 0.4";
	colors[1]     = "0.9 0.1 0.0 0.4";
   colors[2]     = "0.9 0.1 0.0 0.0";
   sizes[0]      = 0.0;
	sizes[1]      = 1.0;
	sizes[2]      = 0.0;

   times[0] = 0;
   times[1] = 0.3;
   times[2] = 1;

	useInvAlpha = false;
};
datablock ParticleEmitterData(PorterX2TrailEmitter)
{
   ejectionPeriodMS = 3;
   periodVarianceMS = 0;
   ejectionVelocity = 0.0;
   velocityVariance = 0.0;
   ejectionOffset   = 0.0;
   thetaMin         = 0;
   thetaMax         = 90;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "PorterX2TrailParticle";

   uiName = "Porter X2 Trail";
};


datablock ProjectileData(PorterX2Projectile)
{
   projectileShapeName = "base/data/shapes/empty.dts";
   directDamage        = 400;
   directDamageType    = $DamageType::RayGun;
   radiusDamageType    = $DamageType::RayGun;
   brickExplosionRadius = 0;
   brickExplosionImpact = true;          //destroy a brick if we hit it directly?
   brickExplosionForce  = 10;
   brickExplosionMaxVolume = 1;          //max volume of bricks that we can destroy
   brickExplosionMaxVolumeFloating = 2;  //max volume of bricks that we can destroy if they aren't connected to the ground
   impactImpulse     = 0;
   verticalImpulse  = 0;
   explosion           = PorterX2Explosion;
   bloodExplosion        = PorterX2ExplosionEmitter;
   particleEmitter       = PorterX2TrailEmitter;
   explodeOnPlayerImpact = true;
   explodeOnDeath        = true;
   muzzleVelocity      = 90;
   velInheritFactor    = 1;
   armingDelay         = 00;
   lifetime            = 4000;
   fadeDelay           = 3500;
   bounceElasticity    = 0.5;
   bounceFriction      = 0.20;
   isBallistic         = false;
   gravityMod = 0.0;
   hasLight    = false;
   lightRadius = 3.0;
   lightColor  = "0 0 0.5";
   uiName = "Porter X2 Laser";
};

//////////

// item //

//////////

datablock ItemData(PorterX2Item)
{
 category = "Weapon";  // Mission editor category
 className = "Weapon"; // For inventory system
  // Basic Item Properties
 shapeFile = "./Raygun.dts";
 rotate = false;
 mass = 1;
 density = 0.2;
 elasticity = 0.2;
 friction = 0.6;
 emap = true;
 //gui stuff
 uiName = "Porter X2";
 iconName = "./UI_Raygun";
 doColorShift = true;
 colorShiftColor = "0.25 0.25 0.25 1.000";
  // Dynamic properties defined by the scripts
 image = PorterX2Image;
 canDrop = true;
 maxAmmo = 40;
 maxSideAmmo=200;
 canReload = 1;
};

////////////////

//weapon image//

////////////////

datablock ShapeBaseImageData(PorterX2Image)
{
   // Basic Item properties
  shapeFile = "./Raygun.dts";
   emap = true;
   // Specify mount point & offset for 3rd person, and eye offset
   // for first person rendering.
   mountPoint = 0;
   offset = "0 0 0";
   eyeOffset = 0; //"0.7 1.2 -0.5";
   rotation = eulerToMatrix( "0 0 0" );
   // When firing from a point offset from the eye, muzzle correction
   // will adjust the muzzle vector to point to the eye LOS point.
   // Since this weapon doesn't actually fire from the muzzle point,
   // we need to turn this off.  
   correctMuzzleVector = true;
   // Add the WeaponImage namespace as a parent, WeaponImage namespace
   // provides some hooks into the inventory system.
   className = "WeaponImage";
   // Projectile && Ammo.
   item = PorterX2Item;
   ammo = " ";
   projectile = PorterX2Projectile;
   projectileType = Projectile;
   //melee particles shoot from eye node for consistancy
   melee = false;
   //raise your arm up or not
   armReady = true;
   doColorShift = true;
   colorShiftColor = PorterX2Item.colorShiftColor;//"0.400 0.196 0 1.000";

stateName[0]    = "Activate";
 stateTimeoutValue[0]   = 0.3;
 stateWaitForTimeout[0]   = true;
 stateTransitionOnTimeout[0]  = "LoadCheckA";
 stateSound[0]    = weaponSwitchSound;
 
 stateName[1]                     = "Ready";
 stateTransitionOnTriggerDown[1]  = "checkDT";
 stateAllowImageChange[1]         = true;
 stateTimeoutValue[1]   = 0.01;
 stateTransitionOnNoAmmo[1]  = "Empty";
 
 stateName[2]                     = "Fire";
 stateTransitionOnTimeout[2]      = "FireLoadCheckA";
 stateTimeoutValue[2]             = 0.3333;
 stateFire[2]                     = true;
 stateAllowImageChange[2]         = false;
 stateSequence[2]   = "Fire";
 stateScript[2]    = "onFire";
 stateWaitForTimeout[2]   = true;
 stateSound[2]    = RaygunFireSound;
  stateEjectShell[2] = false;  
 
 stateName[4]    = "LoadCheckA";
 stateScript[4]    = "onLoadCheck";
 stateTimeoutValue[4]   = 0;
 stateTransitionOnTimeout[4]  = "LoadCheckB";
 
 stateName[5]    = "LoadCheckB";
 stateTransitionOnAmmo[5]  = "Ready";
 stateTransitionOnNoAmmo[5]  = "checkSC";
 
 stateName[6]    = "Reload";
 stateTimeoutValue[6]   = 2.6;
 stateScript[6]    = "onReloadStart";
 stateTransitionOnTimeout[6]  = "Wait";
 stateWaitForTimeout[6]   = true;
 stateSound[6]    = Block_MoveBrick_Sound;
 
 stateName[7]    = "Wait";
 stateTimeoutValue[7]   = 0.4;
 stateScript[7]    = "onReloaded";
 stateTransitionOnTimeout[7]  = "Ready";
 stateSound[7]    = Block_PlantBrick_Sound;
 
 stateName[8]    = "FireLoadCheckA";
 stateScript[8]    = "onLoadCheck";
 stateTimeoutValue[8]   = 0;
 stateTransitionOnTimeout[8]  = "FireLoadCheckB";
 
 stateName[9]    = "FireLoadCheckB";
 stateTransitionOnAmmo[9]  = "Smoke";
 stateTransitionOnNoAmmo[9]  = "ReloadSmoke";
 
 stateName[10]     = "Smoke";
 stateTimeoutValue[10]   = 0;
 stateTransitionOnTimeout[10]     = "Ready";
 
 stateName[11]     = "ReloadSmoke";
 stateTimeoutValue[11]   = 0.2;
 stateTransitionOnTimeout[11]  = "Empty";
 
 stateName[12] = "checkDT";
 stateScript[12] = "onDT";
 stateTimeoutValue[12] = 0;
 stateWaitForTimeout[12] = true;
 stateTransitionOnTimeout[12] = "pathDT";
 
 stateName[13] = "pathDT";
 stateTransitionOnLoaded[13] = "Fire";
 stateTransitionOnNotLoaded[13] = "FastFire";
 
 stateName[14]                     = "FastFire";
 stateTransitionOnTimeout[14]      = "FireLoadCheckA";
 stateTimeoutValue[14]             = 0.25;
 stateFire[14]                     = true;
 stateAllowImageChange[14]         = false;
 stateSequence[14]   = "Fire";
 stateScript[14]    = "onFire";
 stateWaitForTimeout[14]   = true;
 stateSound[14]    = RaygunFireSound;
  stateEjectShell[14] = false;
 
 stateName[15] = "checkSC";
 stateScript[15] = "onSC";
 stateTimeoutValue[15] = 0;
 stateWaitForTimeout[12] = true;
 stateTransitionOnTimeout[15] = "pathSC";
 
 stateName[16] = "pathSC";
 stateTransitionOnLoaded[16] = "Reload";
 stateTransitionOnNotLoaded[16] = "FastReload";
 
 stateName[17]    = "FastReload";
 stateTimeoutValue[17]   = 1.3;
 stateScript[17]    = "onReloadStart";
 stateTransitionOnTimeout[17]  = "FastWait";
 stateWaitForTimeout[17]   = true;
 stateSound[17]    = Block_MoveBrick_Sound;
 
 stateName[18]    = "FastWait";
 stateTimeoutValue[18]   = 0.2;
 stateScript[18]    = "onReloaded";
 stateTransitionOnTimeout[18]  = "Ready";
 stateSound[18]    = Block_PlantBrick_Sound;
 
 stateName[19]	= "Empty";
 stateTransitionOnAmmo[19] = "checkSC";
};

function PorterX2Image::onDT(%this,%obj,%slot){
	%state=1;
	if(%obj.client.hasDT){
		%state=0;
	}
	%obj.setImageLoaded(%slot,%state);
}

function PorterX2Image::onSC(%this,%obj,%slot){
	%state=1;
	if(%obj.client.hasSC){
		%state=0;
	}
	%obj.setImageLoaded(%slot,%state);
}

function PorterX2Image::onReloadStart(%this,%obj,%slot)
{
        %obj.playThread(2, shiftLeft);
}
function PorterX2Image::onReloaded(%this,%obj,%slot)
{
	%obj.playThread(2, shiftAway);
	
	while(%obj.toolAmmo[%obj.currTool] < %this.item.maxAmmo && %obj.client.SideColdCellsX2 > 0){
		%obj.toolAmmo[%obj.currTool]++;
		%obj.client.SideColdCellsX2--;
	}
	
	%obj.setImageAmmo(%slot,1);

	centerPrint(%obj.client,"<color:00ff00><just:right><br>" @ %obj.toolAmmo[%obj.currTool] @ "/" @ %obj.client.SideColdCellsX2 @ " Cold Cells",0);
}
function PorterX2Image::onMount(%this,%obj,%slot){
	if(%obj.client.SideColdCellsX2 $= "")
		%obj.client.SideColdCellsX2=%this.item.maxSideAmmo;
}
function PorterX2Image::onUnMount(%this,%obj,%slot)
{
    %obj.playThread(2, root);
	centerPrint(%obj.client,"",-1);
}
function PorterX2Image::onFire(%this,%obj,%slot)
{ 
    %obj.toolAmmo[%obj.currTool]--;
	centerPrint(%obj.client,"<color:00ff00><just:right><br>" @ %obj.toolAmmo[%obj.currTool] @ "/" @ %obj.client.SideColdCellsX2 @ " Cold Cells",0);

    if(%obj.getDamagePercent() < 1.0)
        %obj.playThread(2, shiftAway);
                                
	%projectile = %this.projectile;
	%spread = 0.0009;
	if(%obj.client.hasDS){
		%spread*=0.65;
		NZ_DeadshotAim(%obj);
	}
	%shellcount = 1;
	for(%shell=0;%shell<%shellcount;%shell++)
	{
		%vector = %obj.getMuzzleVector(%slot);
		%objectVelocity = %obj.getVelocity();
		%vector1 = VectorScale(%vector,%projectile.muzzleVelocity);
		%vector2 = VectorScale(%objectVelocity,%projectile.velInheritFactor);
		%velocity = VectorAdd(%vector1,%vector2);
		%x = (getRandom() - 0.5) * 10 * 3.1415926 * %spread;
		%y = (getRandom() - 0.5) * 10 * 3.1415926 * %spread;
		%z = (getRandom() - 0.5) * 10 * 3.1415926 * %spread;
		%mat = MatrixCreateFromEuler(%x @ " " @ %y @ " " @ %z);
		%velocity = MatrixMulVector(%mat,%velocity);
		%p = new (%this.projectileType)()
		{
			dataBlock = %projectile;
			initialVelocity = %velocity;
			initialPosition = %obj.getMuzzlePoint(%slot);
			sourceObject = %obj;
			sourceSlot = %slot;
			client = %obj.client;
		};
		MissionCleanup.add(%p);
		return %p;
	}
}



function PorterX2Projectile::damage(%this,%obj,%col,%fade,%pos,%normal)
{
   if(%this.directDamage <= 0)
      return;

   %damageType = $DamageType::Direct;
   if(%this.DirectDamageType)
      %damageType = %this.DirectDamageType;

   %scale = getWord(%obj.getScale(), 2);
   %directDamage = %this.directDamage * %scale;

   if(%col.getType() & $TypeMasks::PlayerObjectType)
   {
      %col.damage(%obj, %pos, %directDamage, %damageType);
   }
   else
   {
      %col.damage(%obj, %pos, %directDamage, %damageType);
   }	
}
