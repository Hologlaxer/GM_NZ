//gun.cs

//muzzle flash effects
datablock ParticleData(WWDG2JZFlashParticle : WWDG2FlashParticle)
{
	colors[0]     = "1.0 0.2 0.0 0.9";
	colors[1]     = "1.0 0.0 0.0 0.0";
};
datablock ParticleEmitterData(WWDG2JZFlashEmitter : WWDG2FlashEmitter)
{
   particles = "WWDG2JZFlashParticle";

   uiName = "Wunderwaffe DG-2 JZ Flash";
};

datablock ParticleData(WWDG2JZExplosionParticle : WWDG2ExplosionParticle)
{
	colors[0]     = "1.0 0.2 0.0 0.9";
	colors[1]     = "1.0 0.0 0.0 0.0";
};

datablock ParticleEmitterData(WWDG2JZExplosionEmitter : WWDG2ExplosionEmitter)
{
   particles = "WWDG2JZExplosionParticle";
   
   uiName = "Wunderwaffe DG-2 JZ Hit";
};

datablock ExplosionData(WWDG2JZExplosion : WWDG2Explosion)
{
   //explosionShape = "";
	//soundProfile = bulletHitSound;
	
   particleEmitter = WWDG2JZExplosionEmitter;
	
   lightStartColor = "1.0 0.2 0.0";
   lightEndColor = "0 0 0";
};

datablock ParticleData(WWDG2JZTrailParticle : WWDG2TrailParticle)
{
	colors[0]     = "1.0 0.4 0.0 0.9";
	colors[1]     = "1.0 0.2 0.0 0.0";
};
datablock ParticleEmitterData(WWDG2JZTrailEmitter : WWDG2TrailEmitter)
{
   particles = "WWDG2JZTrailParticle";

   uiName = "Wunderwaffe DG-2 JZ Trail";
};

//AddDamageType("WWDG2",   '<bitmap:add-ons/Weapon_Wunderwaffe/CI_WWDG2> %1',    '%2 <bitmap:add-ons/Weapon_Wunderwaffe/CI_WWDG2> %1',0.2,1);
datablock ProjectileData(WWDG2JZProjectile)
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
   explosion           = WWDG2JZExplosion;
   particleEmitter     = WWDG2JZTrailEmitter; //bulletTrailEmitter;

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

   uiName = "Wunderwaffe JZ Bullet";
};

//////////
// item //
//////////
datablock ItemData(WunderwaffeDG2JZItem)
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
	uiName = "Wunderwaffe DG-2 JZ";
	iconName = "./icon_WWDG-2";
	doColorShift = true;
	colorShiftColor = "0.9 0.5 0.1 1.000";

	 // Dynamic properties defined by the scripts
	image = WunderwaffeDG2JZImage;
	canDrop = true;
};

////////////////
//weapon image//
////////////////
datablock ShapeBaseImageData(WunderwaffeDG2JZImage)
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
   item = BowItem;
   ammo = " ";
   projectile = WWDG2JZProjectile;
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
   colorShiftColor = WunderwaffeDG2JZItem.colorShiftColor;//"0.400 0.196 0 1.000";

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
	stateEmitter[3]					= WWDG2JZFlashEmitter;
	stateEmitterTime[3]				= 0.2;
	stateEmitterNode[3]				= "muzzlePoint";
	
	stateName[4]					= "Empty";
	stateAllowImageChange[4]		= true;
	stateTransitionOnAmmo[4]		= "checkSC";
	
	stateName[5]					= "Reload";
	stateSound[5]					= WWDG2ReloadSound;
	stateAllowImageChange[5]		= false;
	stateTimeoutValue[5]			= 4.7;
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
	stateEmitter[8]					= WWDG2JZFlashEmitter;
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
	stateTimeoutValue[11]			= 2.35;
	stateScript[11]					= "onFastReload";
	stateTransitionOnTimeout[11]		= "AmmoCheck";
	
};

function WunderwaffeDG2JZImage::onAmmoCheck(%this,%obj,%slot){
	if(%obj.client.WWDG2JZAmmo < 1)
		%obj.setImageAmmo(%slot,0);
	else
		%obj.setImageAmmo(%slot,1);
}

function WunderwaffeDG2JZImage::onFire(%this,%obj,%slot){
	
	if(%obj.client.WWDG2JZAmmo > 0){
		
		%obj.playThread(2,plant);
		
		%obj.client.WWDG2JZAmmo--;
		
		%shots="\c3";
		for(%i=0;%i<%obj.client.WWDG2JZAmmo;%i++){
			if(%i == 3)
				%shots=%shots @ "<br>\c3[\c6|\c3] ";
			else
				if(%i != 2 || %i != 5)
					%shots=%shots @ "[\c6|\c3] ";
				else
					%shots=%shots @ "[\c6|\c3]";
		}
		
		%shots=%shots @ "<br>(Reserve: " @ %obj.client.WWDG2JZSideAmmo @ ")";
		
		centerPrint(%obj.client,"<br><br><just:right>" @ %shots);
		
		Parent::onFire(%this,%obj,%slot);
	}
	
}

function WunderwaffeDG2JZImage::onReload(%this,%obj,%slot){
	
	//Animation shit.
	%obj.playThread(2,plant);
	%obj.schedule(500,"playThread",2,ShiftLeft);
	%obj.schedule(4200,"playThread",2,ShiftRight);
	%obj.schedule(4700,"playThread",2,plant);
	
	while(%obj.client.WWDG2JZSideAmmo && %obj.client.WWDG2JZAmmo < 6){
		%obj.client.WWDG2JZAmmo++;
		%obj.client.WWDG2JZSideAmmo--;
	}
	
	%shots="<br><br><just:right>\c3[\c6|\c3] [\c6|\c3] [\c6|\c3]<br>\c3[\c6|\c3] [\c6|\c3] [\c6|\c3]<br>(Reserve: " @ %obj.client.WWDG2JZSideAmmo @ ")";
	
	schedule(4700,0,"centerPrint",%obj.client,%shots);
	
}

function WunderwaffeDG2JZImage::onFastReload(%this,%obj,%slot){
	
	//Animation shit.
	%obj.playThread(2,plant);
	%obj.schedule(250,"playThread",2,ShiftLeft);
	%obj.schedule(2100,"playThread",2,ShiftRight);
	%obj.schedule(2350,"playThread",2,plant);
	
	while(%obj.client.WWDG2JZSideAmmo && %obj.client.WWDG2JZAmmo < 6){
		%obj.client.WWDG2JZAmmo++;
		%obj.client.WWDG2JZSideAmmo--;
	}
	
	%shots="<br><br><just:right>\c3[\c6|\c3] [\c6|\c3] [\c6|\c3]<br>\c3[\c6|\c3] [\c6|\c3] [\c6|\c3]<br>(Reserve: " @ %obj.client.WWDG2JZSideAmmo @ ")";
	
	schedule(2350,0,"centerPrint",%obj.client,%shots);
	
}

function WunderwaffeDG2JZImage::onMount(%this,%obj,%slot){
	
	if(%obj.client.WWDG2JZAmmo $= "")
		%obj.client.WWDG2JZAmmo=6;
	
	if(%obj.client.WWDG2JZSideAmmo $= "")
		%obj.client.WWDG2JZSideAmmo=30;
	
	%shots="\c3";
	for(%i=0;%i<%obj.client.WWDG2JZAmmo;%i++){
		if(%i == 3)
			%shots=%shots @ "<br>\c3[\c6|\c3] ";
		else
			if(%i != 2 || %i != 5)
				%shots=%shots @ "[\c6|\c3] ";
			else
				%shots=%shots @ "[\c6|\c3]";
	}
	
	%shots=%shots @ "<br>(Reserve: " @ %obj.client.WWDG2JZSideAmmo @ ")";
	
	if(%obj.client.WWDG2JZAmmo < 1){
		%obj.setImageAmmo(%slot,false);
	}
	
	centerPrint(%obj.client,"<br><br><just:right>" @ %shots);
	
	Parent::onMount(%this,%obj,%slot);
	
}

function WunderwaffeDG2JZImage::onUnMount(%this,%obj,%slot){
	
	centerPrint(%obj.client,"");
	
	Parent::onUnMount(%this,%obj,%slot);
	
}

function WWDG2JZProjectile::onCollision(%this,%obj,%col,%fade,%pos,%normal){
	
	if(%col.getType() & $TypeMasks::PlayerObjectType){
		
		//Okay good, just one check.
		if(minigameCanDamage(%obj.sourceObject,%col)){
			//We are good.
			
			Wunderwaffe_Shock(%col);
			
			//Create a simset containing all victims >:)
			%victims=new SimSet();
			
			%victims.add(%col);
			
			schedule(375,0,"WunderwaffeDG2_Loop",%obj.sourceObject,%col,%victims);
			
			return; //custom shit.
		}
		
	}
	
	parent::onCollision(%this,%obj,%col,%fade,%pos,%normal);
}

function WunderwaffeDG2JZImage::onDT(%this,%obj,%slot){
	%state=1;
	if(%obj.client.hasDT){
		%state=0;
	}
	%obj.setImageLoaded(%slot,%state);
}

function WunderwaffeDG2JZImage::onSC(%this,%obj,%slot){
	%state=1;
	if(%obj.client.hasSC){
		%state=0;
	}
	%obj.setImageLoaded(%slot,%state);
}
