//gun.cs

//audio
datablock AudioProfile(WWDG2EquipSound)
{
  filename    = "./WaffeEquipSound.wav";
   description = AudioClose3d;
   preload = true;
};

datablock AudioProfile(WWDG2FireSound)
{
  filename    = "./WaffeFireShot.wav";
   description = AudioClose3d;
   preload = true;
};

datablock AudioProfile(WWDG2ReloadSound)
{
  filename    = "./WaffeReload.wav";
   description = AudioClose3d;
   preload = true;
};

datablock AudioProfile(WWDG2FastReloadSound)
{
  filename    = "./WaffeFastReload.wav";
   description = AudioClose3d;
   preload = true;
};

//muzzle flash effects
datablock ParticleData(WWDG2FlashParticle)
{
	dragCoefficient      = 3;
	gravityCoefficient   = 0.0;
	inheritedVelFactor   = 0.2;
	constantAcceleration = 0.0;
	lifetimeMS           = 50;
	lifetimeVarianceMS   = 10;
	textureName          = "base/data/particles/star1";
	spinSpeed		= 10.0;
	spinRandomMin		= -500.0;
	spinRandomMax		= 500.0;
	colors[0]     = "0.4 0.9 1.0 0.9";
	colors[1]     = "0.0 0.4 0.9 0.0";
	sizes[0]      = 0.5;
	sizes[1]      = 1.0;

	useInvAlpha = false;
};
datablock ParticleEmitterData(WWDG2FlashEmitter)
{
   ejectionPeriodMS = 5;
   periodVarianceMS = 0;
   ejectionVelocity = 1.0;
   velocityVariance = 1.0;
   ejectionOffset   = 0.1;
   thetaMin         = 0;
   thetaMax         = 90;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "WWDG2FlashParticle";

   uiName = "Wunderwaffe DG-2 Flash";
};

datablock ParticleData(WWDG2ExplosionParticle)
{
	dragCoefficient      = 8;
	gravityCoefficient   = 0.0;
	inheritedVelFactor   = 0.0;
	constantAcceleration = 0.0;
	lifetimeMS           = 100;
	lifetimeVarianceMS   = 20;
	textureName          = "base/data/particles/star1";
	spinSpeed		= 500.0;
	spinRandomMin		= -500.0;
	spinRandomMax		= 500.0;
	colors[0]     = "0.4 0.9 1.0 0.9";
	colors[1]     = "0.0 0.4 0.9 0.0";
	sizes[0]      = 2;
	sizes[1]      = 1;

	useInvAlpha = false;
};
datablock ParticleEmitterData(WWDG2ExplosionEmitter)
{
	lifeTimeMS = 100;

   ejectionPeriodMS = 5;
   periodVarianceMS = 0;
   ejectionVelocity = 1.0;
   velocityVariance = 0.0;
   ejectionOffset   = 0.0;
   thetaMin         = 89;
   thetaMax         = 90;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "WWDG2ExplosionParticle";

   useEmitterColors = true;
   uiName = "Wunderwaffe DG-2 Hit";
};

datablock ExplosionData(WWDG2Explosion)
{
   //explosionShape = "";
	//soundProfile = bulletHitSound;

   lifeTimeMS = 200;

   particleEmitter = WWDG2ExplosionEmitter;
   particleDensity = 12;
   particleRadius = 0.75;

   faceViewer     = true;
   explosionScale = "1 1 1";

   shakeCamera = false;
   camShakeFreq = "10.0 11.0 10.0";
   camShakeAmp = "1.0 1.0 1.0";
   camShakeDuration = 0.5;
   camShakeRadius = 10.0;

   // Dynamic light
   lightStartRadius = 3;
   lightEndRadius = 3;
   lightStartColor = "0.4 0.9 1.0";
   lightEndColor = "0 0 0";
};

datablock ParticleData(WWDG2TrailParticle)
{
	dragCoefficient      = 3;
	gravityCoefficient   = 0;
	inheritedVelFactor   = 0.0;
	constantAcceleration = 0.0;
	lifetimeMS           = 100;
	lifetimeVarianceMS   = 20;
	textureName          = "./bolt";
	spinSpeed		= 100.0;
	spinRandomMin		= -50.0;
	spinRandomMax		= 50.0;
	colors[0]     = "1.0 1.0 1.0 0.9";
	colors[1]     = "0.45 0.85 1.0 0.9";
	sizes[0]      = 1.0;
	sizes[1]      = 0.5;

	useInvAlpha = false;
};
datablock ParticleEmitterData(WWDG2TrailEmitter)
{
   ejectionPeriodMS = 5;
   periodVarianceMS = 0;
   ejectionVelocity = 0.5;
   velocityVariance = 1.0;
   ejectionOffset   = 0.2;
   thetaMin         = 0;
   thetaMax         = 90;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "WWDG2TrailParticle";

   uiName = "Wunderwaffe DG-2 Trail";
};

AddDamageType("WWDG2",   '<bitmap:add-ons/Weapon_Wunderwaffe/CI_WWDG2> %1',    '%2 <bitmap:add-ons/Weapon_Wunderwaffe/CI_WWDG2> %1',0.2,1);
datablock ProjectileData(WWDG2Projectile)
{
   projectileShapeName = "base\data\shapes\empty.dts";
   directDamage        = 9999999; //infinity.
   directDamageType    = $DamageType::WWDG2;
   radiusDamageType    = $DamageType::WWDG2;

   brickExplosionRadius = 0;
   brickExplosionImpact = true;          //destroy a brick if we hit it directly?
   brickExplosionForce  = 10;
   brickExplosionMaxVolume = 1;          //max volume of bricks that we can destroy
   brickExplosionMaxVolumeFloating = 2;  //max volume of bricks that we can destroy if they aren't connected to the ground

   impactImpulse	     = 400;
   verticalImpulse	  = 400;
   explosion           = WWDG2Explosion;
   particleEmitter     = WWDG2TrailEmitter; //bulletTrailEmitter;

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

   uiName = "Wunderwaffe Bullet";
};

datablock ParticleData(WWDG2FakeTrailParticle)
{
	dragCoefficient      = 3;
	gravityCoefficient   = 0;
	inheritedVelFactor   = 0.0;
	constantAcceleration = 0.0;
	lifetimeMS           = 500; //This is the only difference, it is just to make it seems like a chain.
	lifetimeVarianceMS   = 20;
	textureName          = "./bolt";
	spinSpeed		= 100.0;
	spinRandomMin		= -50.0;
	spinRandomMax		= 50.0;
	colors[0]     = "1.0 1.0 1.0 0.9";
	colors[1]     = "0.45 0.85 1.0 0.9";
	sizes[0]      = 1.0;
	sizes[1]      = 0.5;

	useInvAlpha = false;
};
datablock ParticleEmitterData(WWDG2FakeTrailEmitter)
{
   ejectionPeriodMS = 5;
   periodVarianceMS = 0;
   ejectionVelocity = 0.5;
   velocityVariance = 1.0;
   ejectionOffset   = 0.2;
   thetaMin         = 0;
   thetaMax         = 90;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "WWDG2FakeTrailParticle";

   uiName = "Wunderwaffe DG-2 Trail";
};

datablock ProjectileData(WWDG2FakeProjectile)
{
   projectileShapeName = "base\data\shapes\empty.dts";
   directDamage        = 0; //infinity.
   directDamageType    = $DamageType::WWDG2;
   radiusDamageType    = $DamageType::WWDG2;

   brickExplosionRadius = 0;
   brickExplosionImpact = true;          //destroy a brick if we hit it directly?
   brickExplosionForce  = 10;
   brickExplosionMaxVolume = 1;          //max volume of bricks that we can destroy
   brickExplosionMaxVolumeFloating = 2;  //max volume of bricks that we can destroy if they aren't connected to the ground

   impactImpulse	     = 400;
   verticalImpulse	  = 400;
   explosion           = WWDG2Explosion;
   particleEmitter     = WWDG2FakeTrailEmitter; //bulletTrailEmitter;

   muzzleVelocity      = 25;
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

   uiName = "";
};

//////////
// item //
//////////
datablock ItemData(WunderwaffeDG2Item)
{
	category = "Weapon";  // Mission editor category
	className = "Weapon"; // For inventory system

	 // Basic Item Properties
	shapeFile = "./Wunderwaffe.dts";
	rotate = false;
	mass = 1;
	density = 0.2;
	elasticity = 0.2;
	friction = 0.6;
	emap = true;

	//gui stuff
	uiName = "Wunderwaffe DG-2";
	iconName = "./icon_WWDG-2";
	doColorShift = true;
	colorShiftColor = "0.9 0.5 0.1 1.000";

	 // Dynamic properties defined by the scripts
	image = WunderwaffeDG2Image;
	canDrop = true;
	
	NZ_Upgrade=WunderwaffeDG2JZItem;
};

////////////////
//weapon image//
////////////////
datablock ShapeBaseImageData(WunderwaffeDG2Image)
{
   // Basic Item properties
   shapeFile = "./Wunderwaffe.dts";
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
   item = WunderwaffeDG2Item;
   ammo = " ";
   projectile = WWDG2Projectile;
   projectileType = Projectile;

	casing = gunShellDebris;
	shellExitDir        = "1.0 -1.3 1.0";
	shellExitOffset     = "0 0 0";
	shellExitVariance   = 15.0;	
	shellVelocity       = 7.0;

   //melee particles shoot from eye node for consistancy
   melee = false;
   //raise your arm up or not
   armReady = true;

   doColorShift = true;
   colorShiftColor = WunderwaffeDG2Item.colorShiftColor;//"0.400 0.196 0 1.000";

   //casing = " ";

   // Images have a state system which controls how the animations
   // are run, which sounds are played, script callbacks, etc. This
   // state system is downloaded to the client so that clients can
   // predict state changes and animate accordingly.  The following
   // system supports basic ready->fire->reload transitions as
   // well as a no-ammo->dryfire idle state.

   // Initial start up state
	stateName[0]                     = "Activate";
	stateTimeoutValue[0]             = 1.0;
	stateTransitionOnTimeout[0]       = "AmmoCheck";
	stateSound[0]					= WWDG2EquipSound;
	
	stateName[1]					= "Ready";
	stateAllowImageChange[1]		= true;
	stateTransitionOnNoAmmo[1]		= "Empty";
	stateTransitionOnTriggerDown[1]	= "checkDT";
	
	stateName[2]					= "AmmoCheck";
	stateAllowImageChange[2]		= true;
	stateScript[2]					= "onAmmoCheck";
	stateTimeoutValue[2]			= 0.0;
	stateTransitionOnTimeout[2]		= "Ready";
	
	stateName[3]                    = "Fire";
	stateSound[3]					= WWDG2FireSound;
	stateTransitionOnTimeout[3]     = "AmmoCheck";
	stateTimeoutValue[3]            = 1.0;
	stateFire[3]                    = true;
	stateAllowImageChange[3]        = false;
	stateSequence[2]                = "Fire";
	stateScript[3]                  = "onFire";
	stateWaitForTimeout[3]			= true;
	stateEmitter[3]					= WWDG2FlashEmitter;
	stateEmitterTime[3]				= 0.2;
	stateEmitterNode[3]				= "muzzlePoint";
	
	stateName[4]					= "Empty";
	stateAllowImageChange[4]		= true;
	stateTransitionOnAmmo[4]		= "checkSC";
	
	stateName[5]					= "Reload";
	stateSound[5]					= WWDG2ReloadSound;
	stateAllowImageChange[5]		= false;
	stateTimeoutValue[5]			= 6.0;
	stateScript[5]					= "onReload";
	stateTransitionOnTimeout[5]		= "AmmoCheck";
	
	stateName[6] = "checkDT";
	stateScript[6] = "onDT";
	stateTimeoutValue[6] = 0;
	stateWaitForTimeout[6] = true;
	stateTransitionOnTimeout[6] = "pathDT";
 
	stateName[7] = "pathDT";
	stateTransitionOnLoaded[7] = "Fire";
	stateTransitionOnNotLoaded[7] = "FastFire";
	
	stateName[8]                    = "FastFire";
	stateSound[8]					= WWDG2FireSound;
	stateTransitionOnTimeout[8]     = "AmmoCheck";
	stateTimeoutValue[8]            = 0.75;
	stateFire[8]                    = true;
	stateAllowImageChange[8]        = false;
	stateSequence[8]                = "Fire";
	stateScript[8]                  = "onFire";
	stateWaitForTimeout[8]			= true;
	stateEmitter[8]					= WWDG2FlashEmitter;
	stateEmitterTime[8]				= 0.2;
	stateEmitterNode[8]				= "muzzlePoint";
	
	stateName[9] = "checkSC";
	stateScript[9] = "onSC";
	stateTimeoutValue[9] = 0;
	stateWaitForTimeout[9] = true;
	stateTransitionOnTimeout[9] = "pathSC";
 
	stateName[10] = "pathSC";
	stateTransitionOnLoaded[10] = "Reload";
	stateTransitionOnNotLoaded[10] = "FastReload";
	
	stateName[11]					= "FastReload";
	stateSound[11]					= WWDG2FastReloadSound;
	stateAllowImageChange[11]		= false;
	stateTimeoutValue[11]			= 3.0;
	stateScript[11]					= "onFastReload";
	stateTransitionOnTimeout[11]		= "AmmoCheck";
	
};

function WunderwaffeDG2Image::onAmmoCheck(%this,%obj,%slot){
	if(%obj.client.WWDG2Ammo < 1)
		%obj.setImageAmmo(%slot,0);
	else
		%obj.setImageAmmo(%slot,1);
}

function WunderwaffeDG2Image::onFire(%this,%obj,%slot){
	
	if(%obj.client.WWDG2Ammo > 0){
		
		%obj.client.WWDG2Ammo--;
		
		%obj.playThread(2,plant);
		
		%shots="\c3";
		for(%i=0;%i<%obj.client.WWDG2Ammo;%i++){
			if(%i != 2)
				%shots=%shots @ "[\c6|\c3] ";
			else
				%shots=%shots @ "[\c6|\c3]";
		}
		
		%shots=%shots @ "<br>(Reserve: " @ %obj.client.WWDG2SideAmmo @ ")";
		
		centerPrint(%obj.client,"<br><br><just:right>" @ %shots);
		
		Parent::onFire(%this,%obj,%slot);
	}
	
}

function WunderwaffeDG2Image::onReload(%this,%obj,%slot){
	
	//Animation shit.
	%obj.playThread(2,plant);
	%obj.schedule(500,"playThread",2,ShiftLeft);
	%obj.schedule(5500,"playThread",2,ShiftRight);
	%obj.schedule(6000,"playThread",2,plant);
	
	while(%obj.client.WWDG2SideAmmo && %obj.client.WWDG2Ammo < 3){
		%obj.client.WWDG2Ammo++;
		%obj.client.WWDG2SideAmmo--;
	}
	
	%shots="<br><br><just:right>\c3[\c6|\c3] [\c6|\c3] [\c6|\c3]<br>(Reserve: " @ %obj.client.WWDG2SideAmmo @ ")";
	
	schedule(6000,0,"centerPrint",%obj.client,%shots);
	
}

function WunderwaffeDG2Image::onFastReload(%this,%obj,%slot){
	
	//Animation shit.
	%obj.playThread(2,plant);
	%obj.schedule(250,"playThread",2,ShiftLeft);
	%obj.schedule(2750,"playThread",2,ShiftRight);
	%obj.schedule(3000,"playThread",2,plant);
	
	while(%obj.client.WWDG2SideAmmo && %obj.client.WWDG2Ammo < 3){
		%obj.client.WWDG2Ammo++;
		%obj.client.WWDG2SideAmmo--;
	}
	
	%shots="<br><br><just:right>\c3[\c6|\c3] [\c6|\c3] [\c6|\c3]<br>(Reserve: " @ %obj.client.WWDG2SideAmmo @ ")";
	
	schedule(6000,0,"centerPrint",%obj.client,%shots);
	
}

function WunderwaffeDG2Image::onMount(%this,%obj,%slot){
	
	if(%obj.client.WWDG2Ammo $= "")
		%obj.client.WWDG2Ammo=3;
	
	if(%obj.client.WWDG2SideAmmo $= "")
		%obj.client.WWDG2SideAmmo = 15;
	
	%shots="\c3";
	for(%i=0;%i<%obj.client.WWDG2Ammo;%i++){
		if(%i != 2)
			%shots=%shots @ "[\c6|\c3] ";
		else
			%shots=%shots @ "[\c6|\c3]";
	}
	
	%shots=%shots @ "<br>(Reserve: " @ %obj.client.WWDG2SideAmmo @ ")";
	
	if(%obj.client.WWDG2Ammo < 1){
		%obj.setImageAmmo(%slot,false);
	}
	
	centerPrint(%obj.client,"<br><br><just:right>" @ %shots);
	
	Parent::onMount(%this,%obj,%slot);
	
}

function WunderwaffeDG2Image::onUnMount(%this,%obj,%slot){
	
	centerPrint(%obj.client,"");
	
	Parent::onUnMount(%this,%obj,%slot);
	
}

function WWDG2Projectile::onCollision(%this,%obj,%col,%fade,%pos,%normal){
	
	//Create a simset containing all victims >:)
	%victims=new SimSet();
	if(%col.getType() & $TypeMasks::PlayerObjectType){
		
		if(isObject(getMinigameFromObject(%col)) && isObject(getMinigameFromObject(%obj.sourceObject))){
			
			//Okay good, just one check.
			if(minigameCanDamage(%obj.sourceObject,%col)){
				//We are good.
				
				Wunderwaffe_Shock(%col);
				
				%victims.add(%col);
				
				schedule(375,0,"WunderwaffeDG2_Loop",%obj.sourceObject,%col,%victims);
				
				return; //custom shit.
			}
			
		}
		
	}
	
	parent::onCollision(%this,%obj,%col,%fade,%pos,%normal);
}

function WunderwaffeDG2Image::onDT(%this,%obj,%slot){
	%state=1;
	if(%obj.client.hasDT){
		%state=0;
	}
	%obj.setImageLoaded(%slot,%state);
}

function WunderwaffeDG2Image::onSC(%this,%obj,%slot){
	%state=1;
	if(%obj.client.hasSC){
		%state=0;
	}
	%obj.setImageLoaded(%slot,%state);
}

function WunderwaffeDG2_Loop(%obj,%col,%victims){
	
	%count=%victims.getCount();
	if(%count < 10){
		
		%target=0;
		
		%pos=%col.getHackPosition();
		initContainerRadiusSearch(%pos,4.5,$TypeMasks::PlayerObjectType);
		while(isObject(%victim=containerSearchNext())){
			
			if(%victim == %obj)
				continue;
			
			if(%victim.WWDG2Shock)
				continue;
			
			if(%victim.getState() $= "Dead")
				continue;
			
			if(!isObject(getMinigameFromObject(%victim)))
				continue;
			
			if(!minigameCanDamage(%obj,%victim))
				continue;
			
			if(containerRaycast(%pos,%victim.getHackPosition(),$TypeMasks::fxBrickObjectType))
				continue;
			
			%target=%victim;
			break;
		}
		
		if(isObject(%target)){
			
			%pos=%col.getMuzzlePoint(0);
			%vel=vectorScale(vectorNormalize(vectorSub(%target.getHackPosition(),%pos)),WWDG2FakeProjectile.muzzleVelocity);
			
			%p=new Projectile(){
				dataBlock=WWDG2FakeProjectile;
				initialPosition=%pos;
				initialVelocity=%vel;
				sourceObject=%obj;
				client=%obj.client;
			};
			MissionCleanup.add(%p);
			
			Wunderwaffe_Shock(%target);
			%victims.add(%target);
			
			schedule(375,0,"WunderwaffeDG2_Loop",%obj,%target,%victims);
		}else{
			for(%i=%count-1;%i>-1;%i--){
				%victim=%victims.getObject(%i);
				%victim.damage(%obj,%victim.getHackPosition(),WWDG2Projectile.directDamage,WWDG2Projectile.directDamageType);
			}
			%victims.delete();
		}
		
	}else{
		for(%i=0;%i<%count;%i++){
			%victim=%victims.getObject(%i);
			%victim.damage(%obj,%victim.getHackPosition(),WWDG2Projectile.directDamage,WWDG2Projectile.directDamageType);
		}
		%victims.delete();
	}
	
}

//Emitter
datablock ParticleData(WunderwaffeShockParticle)
{
	dragCoefficient      = 3;
	gravityCoefficient   = 0;
	inheritedVelFactor   = 0.0;
	constantAcceleration = 0.0;
	lifetimeMS           = 100;
	lifetimeVarianceMS   = 20;
	textureName          = "./bolt";
	spinSpeed		= 100.0;
	spinRandomMin		= -50.0;
	spinRandomMax		= 50.0;
	colors[0]     = "1.0 1.0 1.0 0.9";
	colors[1]     = "0.45 0.85 1.0 0.9";
	sizes[0]      = 1.0;
	sizes[1]      = 0.5;

	useInvAlpha = false;
};
datablock ParticleEmitterData(WunderwaffeShockEmitter)
{
   ejectionPeriodMS = 5;
   periodVarianceMS = 0;
   ejectionVelocity = 1.0;
   velocityVariance = 1.0;
   ejectionOffset   = 0.75;
   thetaMin         = 0;
   thetaMax         = 90;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "WunderwaffeShockParticle";

   uiName = "Wunderwaffe Shock";
};

//The image
datablock ShapeBaseImageData(WunderwaffeShockImage){
	
	shapeFile="base/data/shapes/empty.dts";
	mountPoint=5;
	
	stateName[0] = "Smoke";
	stateTransitionOnTimeout[0] = "Smoke";
	stateWaitForTimeout[0] = true;
	stateTimeoutValue[0] = 1000;
	stateEmitter[0] = WunderwaffeShockEmitter;
	stateEmitterTime[0] = 1000;
	
};

function Wunderwaffe_Shock(%obj){
	//Set shock to true.
	%obj.WWDG2Shock=true;
	
	//Freeze them in spot.
	%obj.setMaxForwardSpeed(0);
	%obj.setMaxSideSpeed(0);
	%obj.setMaxBackwardSpeed(0);
	%obj.setMaxCrouchForwardSpeed(0);
	%obj.setMaxCrouchSideSpeed(0);
	%obj.setMaxCrouchBackwardSpeed(0);
	
	//Mount an image to show they are shocked.
	%obj.mountImage(WunderwaffeShockImage,1);
	
}

exec("./DG2JZ/JZ.cs");

//The package
package Wunderwaffe{
	
	function serverCmdLight(%client)
	{
		//See if we got a player object and not dead.
		if(isObject(%player=%client.player) && %player.getState() !$= "Dead"){
			
			//Do they have an image object?
			if(%image=%player.getMountedImage(0)){
				
				if(%image==WunderwaffeDG2Image.getId()){
					
					if(%player.getImageState(0) $= "Ready" || %player.getImageState(0) $= "Empty"){
						if(%client.WWDG2SideAmmo > 0){
							if(%client.WWDG2Ammo < 1){
								%player.setImageAmmo(0,1);
								return;
							}else if(%client.WWDG2Ammo < 3){
								%player.setImageAmmo(0,0);
								%player.schedule(50,"setImageAmmo",0,1);
								return;
							}
						}
					}
					
				}else if(%image==WunderwaffeDG2JZImage.getId()){
					
					if(%player.getImageState(0) $= "Ready" || %player.getImageState(0) $= "Empty"){
						if(%client.WWDG2JZSideAmmo > 0){
							if(%client.WWDG2JZAmmo == 0){
								%player.setImageAmmo(0,1);
								return;
							}else if(%client.WWDG2JZAmmo < 6){
								%player.setImageAmmo(0,0);
								%player.schedule(50,"setImageAmmo",0,1);
								return;
							}
						}
					}
					
				}
				
			}
			
		}
		
		Parent::serverCmdLight(%client);
	}
	
};activatePackage("Wunderwaffe");
