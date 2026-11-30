
//Static shape for the frozen ice block.
datablock StaticShapeData(FrozenNitrogenShape)
{
  shapeFile = "./IceBlock.dts";
};

//audio
datablock AudioProfile(WHEquipSound)
{
  filename    = "./WinterEquipSound.wav";
   description = AudioClose3d;
   preload = true;
};

datablock AudioProfile(WHFireSound)
{
  filename    = "./WHFireShot.wav";
   description = AudioClose3d;
   preload = true;
};

datablock AudioProfile(WHReloadSound)
{
  filename    = "./WHReload.wav";
   description = AudioClose3d;
   preload = true;
};

//muzzle flash effects
datablock ParticleData(WinterHowlFlashParticle)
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
datablock ParticleEmitterData(WinterHowlFlashEmitter)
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
   particles = "WinterHowlFlashParticle";

   uiName = "Winter Howl Flash";
};

datablock ParticleData(WinterHowlExplosionParticle)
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
datablock ParticleEmitterData(WinterHowlExplosionEmitter)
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
   particles = "WinterHowlExplosionParticle";

   useEmitterColors = true;
   uiName = "Winter Howl Hit";
};

datablock ExplosionData(WinterHowlExplosion)
{
   //explosionShape = "";
	//soundProfile = bulletHitSound;

   lifeTimeMS = 200;

   particleEmitter = WinterHowlExplosionEmitter;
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
   lightStartColor = "0.4 0.8 1.0";
   lightEndColor = "0 0 0";
   
   damageRadius = 0;
   radiusDamage = 0;
};

datablock ParticleData(WinterHowlTrailParticle)
{
	dragCoefficient      = 3;
	gravityCoefficient   = 0;
	inheritedVelFactor   = 0.0;
	constantAcceleration = 0.0;
	lifetimeMS           = 250;
	lifetimeVarianceMS   = 100;
	textureName          = "base/data/particles/cloud";
	spinSpeed		= 100.0;
	spinRandomMin		= -50.0;
	spinRandomMax		= 50.0;
	colors[0]     = "1.0 1.0 1.0 0.8";
	colors[1]     = "0.8 1.0 1.0 0.8";
	colors[2]	  = "0.4 0.8 1.0 0.8";
	sizes[0]      = 1.0;
	sizes[1]      = 1.5;
	sizes[2]	  = 3;

	useInvAlpha = false;
};
datablock ParticleEmitterData(WinterHowlTrailEmitter)
{
   ejectionPeriodMS = 5;
   periodVarianceMS = 0;
   ejectionVelocity = 0.5;
   velocityVariance = 1.0;
   ejectionOffset   = 0.5;
   thetaMin         = 0;
   thetaMax         = 90;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "WinterHowlTrailParticle";

   uiName = "Winter Howl Trail";
};

AddDamageType("WH",   '<bitmap:add-ons/Weapon_Winter_Howl/CI_WH> %1',    '%2 <bitmap:add-ons/Weapon_Winter_Howl/CI_WH> %1',0.2,1);
datablock ProjectileData(WinterHowlProjectile)
{
   projectileShapeName = "base\data\shapes\empty.dts";
   directDamage        = 150; //infinity.
   directDamageType    = $DamageType::WH;
   radiusDamageType    = $DamageType::WH;

   brickExplosionRadius = 0;
   brickExplosionImpact = false;          //destroy a brick if we hit it directly?
   brickExplosionForce  = 10;
   brickExplosionMaxVolume = 1;          //max volume of bricks that we can destroy
   brickExplosionMaxVolumeFloating = 2;  //max volume of bricks that we can destroy if they aren't connected to the ground

   impactImpulse	     = 0;
   verticalImpulse	  = 0;
   explosion           = WinterHowlExplosion;
   particleEmitter     = WinterHowlTrailEmitter; //bulletTrailEmitter;

   muzzleVelocity      = 35;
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

   uiName = "Winter's Howl Winds";
};

//////////
// item //
//////////
datablock ItemData(WinterHowlItem)
{
	category = "Weapon";  // Mission editor category
	className = "Weapon"; // For inventory system

	 // Basic Item Properties
	shapeFile = "./WintersHowl.dts";
	rotate = false;
	mass = 1;
	density = 0.2;
	elasticity = 0.2;
	friction = 0.6;
	emap = true;

	//gui stuff
	uiName = "Winter's Howl";
	iconName = "./icon_WinterHowl";
	doColorShift = true;
	colorShiftColor = "0.1 0.5 0.9 1.000";

	 // Dynamic properties defined by the scripts
	image = WinterHowlImage;
	canDrop = true;
	
	NZ_Upgrade=WinterFuryItem;
};

////////////////
//weapon image//
////////////////
datablock ShapeBaseImageData(WinterHowlImage)
{
   // Basic Item properties
   shapeFile = "./WintersHowl.dts";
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
   item = WinterHowlItem;
   ammo = " ";
   projectile = WinterHowlProjectile;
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
   colorShiftColor = WinterHowlItem.colorShiftColor;//"0.400 0.196 0 1.000";

   //casing = " ";

   // Images have a state system which controls how the animations
   // are run, which sounds are played, script callbacks, etc. This
   // state system is downloaded to the client so that clients can
   // predict state changes and animate accordingly.  The following
   // system supports basic ready->fire->reload transitions as
   // well as a no-ammo->dryfire idle state.

   // Initial start up state
	stateName[0]                     = "Activate";
	stateTimeoutValue[0]             = 0.33;
	stateTransitionOnTimeout[0]       = "AmmoCheck";
	stateSound[0]					= WHEquipSound;
	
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
	stateSound[3]					= WHFireSound;
	stateTransitionOnTimeout[3]     = "AmmoCheck";
	stateTimeoutValue[3]            = 0.33;
	stateFire[3]                    = true;
	stateAllowImageChange[3]        = false;
	stateSequence[2]                = "Fire";
	stateScript[3]                  = "onFire";
	stateWaitForTimeout[3]			= true;
	stateEmitter[3]					= WHFlashEmitter;
	stateEmitterTime[3]				= 0.2;
	stateEmitterNode[3]				= "muzzlePoint";
	
	stateName[4]					= "Empty";
	stateAllowImageChange[4]		= true;
	stateTransitionOnAmmo[4]		= "checkSC";
	
	stateName[5]					= "Reload";
	stateSound[5]					= WHReloadSound;
	stateAllowImageChange[5]		= false;
	stateTimeoutValue[5]			= 3.8;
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
	stateSound[8]					= WHFireSound;
	stateTransitionOnTimeout[8]     = "AmmoCheck";
	stateTimeoutValue[8]            = 0.25;
	stateFire[8]                    = true;
	stateAllowImageChange[8]        = false;
	stateSequence[8]                = "Fire";
	stateScript[8]                  = "onFire";
	stateWaitForTimeout[8]			= true;
	stateEmitter[8]					= WHFlashEmitter;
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
	stateSound[11]					= WHReloadSound;
	stateAllowImageChange[11]		= false;
	stateTimeoutValue[11]			= 1.9;
	stateScript[11]					= "onReload";
	stateTransitionOnTimeout[11]		= "AmmoCheck";
	
};

function WinterHowlImage::onAmmoCheck(%this,%obj,%slot){
	if(%obj.client.WHAmmo < 1)
		%obj.setImageAmmo(%slot,0);
	else
		%obj.setImageAmmo(%slot,1);
}

function WinterHowlImage::onFire(%this,%obj,%slot){
	
	if(%obj.client.WHAmmo > 0){
		
		%obj.client.WHAmmo--;
		
		%shots="\c4";
		for(%i=0;%i<%obj.client.WHAmmo;%i++)
			%shots=%shots @ "|";
		
		%shots = %shots @ "<br>\c4(Reserve: " @ %obj.client.WHSideAmmo @ ")";
		
		centerPrint(%obj.client,"<br><br><just:right>" @ %shots);
		
		Parent::onFire(%this,%obj,%slot);
	}
	
}

function WinterHowlImage::onReload(%this,%obj,%slot){
	
	while(%obj.client.WHAmmo < 6 && %obj.client.WHSideAmmo > 0){
		%obj.client.WHAmmo++; //Reload 3 in.
		%obj.client.WHSideAmmo--;
	}
	
	%shots="\c4";
	for(%i=0;%i<%obj.client.WHAmmo;%i++)
		%shots=%shots @ "|";
	
	%shots = %shots @ "<br>\c4(Reserve: " @ %obj.client.WHSideAmmo @ ")";
	
	
	centerPrint(%obj.client,"<br><br><just:right>" @ %shots);
	
}

function WinterHowlImage::onMount(%this,%obj,%slot){
	
	if(%obj.client.WHAmmo $= "")
		%obj.client.WHAmmo=6;
	
	if(%obj.client.WHSideAmmo $= "")
		%obj.client.WHSideAmmo=24;
	
	%shots="\c4";
	for(%i=0;%i<%obj.client.WHAmmo;%i++){
		%shots=%shots @ "|";
	}
	
	%shots = %shots @ "<br>\c4(Reserve: " @ %obj.client.WHSideAmmo @ ")";
	
	if(%obj.client.WHAmmo < 1)
		%obj.setImageAmmo(%slot,false);
	
	centerPrint(%obj.client,"<br><br><just:right>" @ %shots);
	
	Parent::onMount(%this,%obj,%slot);
	
}

function WinterHowlImage::onUnMount(%this,%obj,%slot){
	
	centerPrint(%obj.client,"");
	
	Parent::onUnMount(%this,%obj,%slot);
	
}

function WinterHowlImage::onDT(%this,%obj,%slot){
	%state=1;
	if(%obj.client.hasDT){
		%state=0;
	}
	%obj.setImageLoaded(%slot,%state);
}

function WinterHowlImage::onSC(%this,%obj,%slot){
	%state=1;
	if(%obj.client.hasSC){
		%state=0;
	}
	%obj.setImageLoaded(%slot,%state);
}

//The package
package NZ_WinterHowl{
	
	function serverCmdLight(%client)
	{
		
		if(isObject(%player=%client.player)){
			
			if(%image=%player.getMountedImage(0)){
				
				if(%player.getImageState(0) $= "Ready" || %player.getImageState(0) $= "Empty"){
					if(%image == WinterHowlImage.getId()){
						
						if(%client.WHSideAmmo > 0){
							if(%client.WHAmmo < 1){
								%player.setImageAmmo(0,true); //Reload it.
								return;
							}else if(%client.WHAmmo < 6 ){
								%player.setImageAmmo(0,false); //To get it to go into reload state.
								%player.schedule(50,"setImageAmmo",0,true); //10ms delay, which is nothing.
								return;
							}
						}
						
					}
					
				}
				
			}
			
		}
		
		Parent::serverCmdLight(%client);
	}
	
	function Projectile::onAdd(%obj, %a, %b)
	{
		Parent::onAdd(%obj, %a, %b);
		if(%obj.getDatablock() == WinterHowlProjectile.getId())
		{
			if(%obj.WHPenetrate $= "")
				%obj.WHPenetrate=4; //Add the penetration value.
		}
	}
	
	function Armor::Damage(%this,%obj,%sourceObject,%pos,%damage,%damageType){
		if(!%obj.isWinterHowled){
			//Winter's howl effect.
			if(%sourceObject.getDataBlock() == WinterHowlProjectile.getId()){
				if(%obj.getDamageLevel() + %damage >= %this.maxDamage){
					//Okay it is the finishing kill, let freeze them to death!
					//Set them to being frozen, so other winter howl shots doesn't disturb.
					%obj.isWinterHowled=true;
					%damage=0;
					
					//Set their speed to 0.
					%obj.setVelocity("0 0 0"); //STOP THEM COMPLETELY IN THEIR TRACK :D
					%obj.setMaxForwardSpeed(0);
					%obj.setMaxSideSpeed(0);
					%obj.setMaxBackwardSpeed(0);
					%obj.setMaxCrouchForwardSpeed(0);
					%obj.setMaxCrouchSideSpeed(0);
					%obj.setMaxCrouchBackwardSpeed(0);
					%obj.WinterHowlAffected=%sourceObject.sourceObject; //Just record what projectile killed them.
					
					%iceBlock = new StaticShape(){
						dataBlock=FrozenNitrogenShape.getId();
					};
					MissionCleanup.add(%iceBlock);
					%iceBlock.setTransform(%obj.getPosition() SPC NZ_eulerToAxis("0 0" SPC getRandom(359)));
					%iceBlock.setNodeColor("ALL","1 1 1 1");
					
					//Animate the freezing ice block animation.
					for(%i=0;%i<11;%i++){
						%scale = %i * 0.1;
						%iceBlock.schedule(100 * %i, "setScale", %scale SPC %scale SPC %scale);
					}
					%iceBlock.schedule(3000,"delete"); //Delete after 3 seconds.
					%obj.schedule(3000,"damage",%sourceObject.sourceObject,%pos,999999,%damageType); //Do 999,999 damage.
					
				}else if(!%obj.isWinterSlowed){
					//Slow them down.
					%obj.setMaxForwardSpeed(%obj.getMaxForwardSpeed()*0.5);
					%obj.setMaxSideSpeed(%obj.getMaxSideSpeed()*0.5);
					%obj.setMaxBackwardSpeed(%obj.getMaxBackwardSpeed()*0.5);
					%obj.setMaxCrouchForwardSpeed(%obj.getMaxCrouchForwardSpeed()*0.5);
					%obj.setMaxCrouchSideSpeed(%obj.getMaxCrouchSideSpeed()*0.5);
					%obj.setMaxCrouchBackwardSpeed(%obj.getMaxCrouchBackwardSpeed()*0.5);
					%obj.isWinterSlowed=true;
				}
			}
		}else if(%sourceObject != %obj.WinterHowlAffected){
			%damage=0;
		}
		Parent::Damage(%this,%obj,%sourceObject,%pos,%damage,%damageType);
	}
};
activatePackage("NZ_WinterHowl");

//Just to override blockland's shitty 100 damage cap.
function WinterHowlProjectile::damage(%this,%obj,%col,%fade,%pos,%normal)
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

//Penetration ability.
function WinterHowlProjectile::onCollision(%this,%obj,%col,%fade,%pos,%normal){
	
	if(%col.getType() & $TypeMasks::PlayerObjectType){
		
		if(isObject(getMinigameFromObject(%col)) && isObject(getMinigameFromObject(%obj.sourceObject))){
			
			//Okay good, just one check.
			if(minigameCanDamage(%obj.sourceObject,%col) && %obj.WHPenetrate){
				
				//Raycast penetration I guess???
				%newPos=vectorAdd(%pos,vectorScale(vectorNormalize(%obj.initialVelocity),2.2));
				if(%ray=containerRaycast(%pos,%endPos,$TypeMasks::PlayerObjectType | $TypeMasks::fxBrickAlwaysObjectType,%col))
					%newPos=getWords(%newPos,1,3);
				
				//We are good, let spawn a new projectile.
				%p = new projectile()
				{
					dataBlock = %obj.getDataBlock();
					initialVelocity = %obj.initialVelocity;
					initialPosition = %newPos;
					sourceObject = %obj.sourceObject;
					sourceSlot = %obj.sourceSlot;
					client = %obj.client;
					WHPenetrate=%obj.WHPenetrate - 1; //Decrease the penetrate by one.
				};
				MissionCleanup.add(%p);
				
			}
			
		}
		
	}
	
	parent::onCollision(%this,%obj,%col,%fade,%pos,%normal);
}

exec("./PAP/WinterFury.cs");
