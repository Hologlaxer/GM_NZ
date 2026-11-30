datablock StaticShapeData(NZ_InstaKillShape)
{
  shapeFile = "./InstaKill.dts";
};

datablock AudioProfile(NZ_InstaKillSound)
{
  filename = "./InstaKill.wav";
  description = AudioClose3d;
  preload = true;
};

datablock StaticShapeData(NZ_DoublePointsShape)
{
  shapeFile = "./DoublePoints.dts";
};

datablock AudioProfile(NZ_DoublePointsSound)
{
  filename = "./DoublePoints.wav";
  description = AudioClose3d;
  preload = true;
};

datablock StaticShapeData(NZ_BonusPointsShape)
{
  shapeFile = "./BonusPoints.dts";
};

datablock StaticShapeData(NZ_NukeShape)
{
  shapeFile = "./Nuke.dts";
};

datablock AudioProfile(NZ_KaboomSound)
{
  filename = "./Kaboom.wav";
  description = AudioClose3d;
  preload = true;
};

datablock StaticShapeData(NZ_CarpenterShape)
{
  shapeFile = "./Carpenter.dts"; //This one have a modified blank texture to achieve gold...
};

datablock AudioProfile(NZ_CarpenterSound)
{
  filename = "./Carpenter.wav";
  description = AudioClose3d;
  preload = true;
};

datablock StaticShapeData(NZ_FiresaleShape)
{
  shapeFile = "./Firesale.dts"; //This one have a modified blank texture to achieve gold...
};

datablock AudioProfile(NZ_FiresaleSound)
{
  filename = "./Firesale.wav";
  description = AudioClose3d;
  preload = true;
};

datablock AudioProfile(NZ_FiresaleMusicSound)
{
  filename = "./FiresaleMusic.wav";
  description = AudioClose3d;
  preload = true;
};

datablock StaticShapeData(NZ_PerkBottleShape)
{
  shapeFile = "./PerkBottle.dts";
};

datablock StaticShapeData(NZ_MaxAmmoShape)
{
  shapeFile = "./MaxAmmo.dts";
};

datablock AudioProfile(NZ_MaxAmmoSound)
{
  filename = "./MaxAmmo.wav";
  description = AudioClose3d;
  preload = true;
};

//Projectile
datablock ParticleData(NZ_PowerupParticle)
{
	dragCoefficient      = 0;
	gravityCoefficient   = 0;
	inheritedVelFactor   = 0.0;
	constantAcceleration = 0.0;
	lifetimeMS           = 100;
	lifetimeVarianceMS   = 0;
	textureName          = "base/lighting/corona";
	spinSpeed		= 0.0;
	spinRandomMin		= -50.0;
	spinRandomMax		= 50.0;
	colors[0]     = "0.5882 1 0.3921 0.5";
	colors[1]     = "0.4509 1 0.1961 0.5";
	sizes[0]      = 3;
	sizes[1]      = 3;
	times[0] = 0.0;
	times[1] = 0.75;

	useInvAlpha = false;
};
datablock ParticleEmitterData(NZ_PowerupEmitter)
{
   ejectionPeriodMS = 20;
   periodVarianceMS = 0;
   ejectionVelocity = 0;
   velocityVariance = 0;
   ejectionOffset   = 0.0;
   thetaMin         = 89;
   thetaMax         = 90;
   phiReferenceVel  = 0;
   phiVariance      = 360;
   overrideAdvance = false;
   particles = "NZ_PowerupParticle";

   useEmitterColors = false;
   uiName = "";
};


function NZ_DropPowerup(%pos,%power,%mini){
	//First, choose what the powerup.
	if(%power == 0){
		%data=NZ_InstaKillShape;
		%type="InstaKill";
		%additionalRotate="0 0";
	}else if(%power == 1){
		%data=NZ_DoublePointsShape;
		%type="DoublePoints";
		%additionalRotate="0 0";
	}else if(%power == 2){
		%data=NZ_CarpenterShape;
		%type="Carpenter";
		%additionalRotate="-45 0";
	}else if(%power == 3){
		%data=NZ_NukeShape;
		%type="Nuke";
		%additionalRotate="0 45";
	}else if(%power == 4){
		%data=NZ_FiresaleShape;
		%type="Firesale";
		%additionalRotate="45 0";
	}else if(%power == 5){
		%data=NZ_MaxAmmoShape;
		%type="MaxAmmo";
		%additionalRotate="0 0";
	}else{
		%data=NZ_PerkBottleShape;
		%type="PerkBottle";
		%additionalRotate="0 0";
	}
	
	//Spawn the powerup
	%powerup=new StaticShape(){
		dataBlock=%data;
		PowerType=%type;
		position=%pos;
		Lifetime=getSimTime();
		eulerRotate=0;
		additionalRotate=%additionalRotate;
	};
	
	//Spawn it's emitter effect
	%emitterNode = new particleemitternode()
	{
        datablock = genericemitternode;
        emitter = NZ_PowerupEmitter;
   	};
	%emitterNode.setScale("0.01 0.01 0.01");
	%emitterNode.setTransform(%powerup.getTransform());
	%powerup.emitterNode=%emitterNode;
	
	MissionCleanup.add(%powerup);
	MissionCleanup.add(%emitterNode);
	
	%mini.NZ_Powerups.add(%powerup);
	%mini.NZ_TotalPowerups++;
	NZ_PowerupSpin(%powerup);
}

function NZ_PowerupSpin(%powerup){
	
	if(isObject(%powerup)){
		%pos=%powerup.getPosition();
		for(%i=1;%i<=10;%i++){
			%powerup.eulerRotate+=2;
			if(%powerup.eulerRotate > 358){
				%powerup.eulerRotate=0;
			}
			%powerup.schedule(10*%i,"setTransform",%pos SPC NZ_eulerToAxis(%powerup.additionalRotate SPC %powerup.eulerRotate));
		}
		
		%leftOver=getSimTime()-%powerup.Lifetime;
		if(%leftOver >= 25000){
			//5 seconds left of their life, start changing transparency.
			if((mFloor(%leftOver * 0.004) % 2) == 1)
				%powerup.unhideNode("ALL");
			else
				%powerup.hideNode("ALL");
		}else if(%leftOver >= 20000){
			//10 seconds left of their life start changing transparency.
			if((mFloor(%leftOver * 0.002) % 2) == 1)
				%powerup.unhideNode("ALL");
			else
				%powerup.hideNode("ALL");
		}
	
		//Spawn in particle effect.
		schedule(100,0,"NZ_PowerupSpin",%powerup);
	}
	
}

function NZ_PickupPowerup(%powerup,%mini){
	
	if(%powerup.PowerType $= "InstaKill"){
		%mini.NZ_InstaKill=120; //30 seconds.
		%mini.play2dAll(NZ_InstaKillSound);
	}
	if(%powerup.PowerType $= "DoublePoints"){
		%mini.NZ_DoublePoints=120; //30 seconds.
		%mini.play2dAll(NZ_DoublePointsSound);
	}
	if(%powerup.PowerType $= "Nuke"){
		for(%i=%mini.NaziZombies.getCount()-1;%i>-1;%i--){
			%zombie=%mini.NaziZombies.getObject(%i);
			//The damage is 999999999999 just so the scale can be broken basically.
			%zombie.isNuked=true;
			%zombie.damage(%zombie,%zombie.getHackPosition(),999999,$DamageType::Default);
		}
		
		for(%i=0;%i<%mini.numMembers;%i++){
			%score=400;
			if(%mini.NZ_DoublePoints)
				%score*=2;
			%mini.member[%i].score+=%score;
		}
		%mini.play2dAll(NZ_KaboomSound);
	}
	if(%powerup.PowerType $= "Carpenter"){
		
		for(%i=0;%i<%mini.NZ_TotalBarricades;%i++){
			
			//First remove all of them then rebuild them.
			%barricade=%mini.NZ_Barricades.getObject(%i);
			for(%p=0;%p<5;%p++)
				if(isObject(%plank=%barricade.planks[%p]))
					%plank.delete();
				
			if(isObject(%barricade.AntiBarrier))
				%barricade.AntiBarrier.delete();
			
			%barricade.takePlank=false; //Just to be safe.
			%barricade.repairing=true;
			
			%barricade.setupPlanks(%mini);
			%barricade.schedule(1000,"resetRepair");
			%barricade.schedule(1000,"resetTake");
			
		}
		
		for(%i=0;%i<%mini.numMembers;%i++){
			%score=200;
			if(%mini.NZ_DoublePoints)
				%score*=2;
			%mini.member[%i].score+=%score;
		}
		%mini.play2dAll(NZ_CarpenterSound);
	}
	if(%powerup.PowerType $= "Firesale"){
		
		%mini.NZ_FireSale=120; //30 seconds.
		
		%mini.play2dAll(NZ_FiresaleSound);
		%mini.play2dAll(NZ_FiresaleMusicSound);
		
		for(%i=%mini.NZ_MysteryTotal-1;%i>-1;%i--){
			%box=%mini.NZ_BoxLocations.getObject(%i);
			if(%box.MysteryBox != %mini.MysteryBox && !isObject(%box.MysteryBox)){
				%box.teddy.delete();
				
				//Add new box.
				%boxBase=new StaticShape(){
					datablock=MysteryBoxCloseShape;
					minigame=%mini;
					ready=true;
					weaponReady=false;
					weapon="";
					buyer="";
					count=getRandom(8,15);
					prevSpawn=%box;
				};
				MissionCleanup.add(%boxBase);
				%box.MysteryBox = %boxBase;
				%boxBase.setTransform(%box.getTransform());
				
				//we need to create a light object.
				%boxBase.light=new fxLight(){
					datablock=NZ_BoxLight;
					position=%boxBase.getPosition();
				};
				MissionCleanup.add(%boxBase.light);
				
			}
		}
	}
	if(%powerup.PowerType $= "PerkBottle"){
		//Time to give a free randomly perk to everyone! Unless they got all eight perks.
		for(%i=0;%i<%mini.numMembers;%i++){
			%client=%mini.member[%i];
			if(%client.PerksCount < 8 && !%client.Downed && isObject(%player=%client.player) && %player.getState() !$= "Dead"){
				
				//First of all we need to remove duplicate perks.
				%perks="JG QR DT SC MK SU PHD DS";
				
				//We will remove perks if they either got it, or the perk machine doesn't exist.
				if(!isObject(%mini.NZ_JuggernogShop) || %client.hasJG){
					for(%n=0;%n<getWordCount(%perks);%n++){
						if(getWord(%perks,%n) $= "JG"){
							%perks=removeWord(%perks,%n);
							break;
						}
					}
				}
				if(!isObject(%mini.NZ_QuickreviveShop) || %client.hasQR){
					for(%n=0;%n<getWordCount(%perks);%n++){
						if(getWord(%perks,%n) $= "QR"){
							%perks=removeWord(%perks,%n);
							break;
						}
					}
				}
				if(!isObject(%mini.NZ_DoubletapShop) || %client.hasDT){
					for(%n=0;%n<getWordCount(%perks);%n++){
						if(getWord(%perks,%n) $= "DT"){
							%perks=removeWord(%perks,%n);
							break;
						}
					}
				}
				if(!isObject(%mini.NZ_SpeedcolaShop) || %client.hasSC){
					for(%n=0;%n<getWordCount(%perks);%n++){
						if(getWord(%perks,%n) $= "SC"){
							%perks=removeWord(%perks,%n);
							break;
						}
					}
				}
				if(!isObject(%mini.NZ_MulekickShop) || %client.hasMK){
					for(%n=0;%n<getWordCount(%perks);%n++){
						if(getWord(%perks,%n) $= "MK"){
							%perks=removeWord(%perks,%n);
							break;
						}
					}
				}
				if(!isObject(%mini.NZ_StaminUpShop) || %client.hasSU){
					for(%n=0;%n<getWordCount(%perks);%n++){
						if(getWord(%perks,%n) $= "SU"){
							%perks=removeWord(%perks,%n);
							break;
						}
					}
				}
				if(!isObject(%mini.NZ_PHDFlopperShop) || %client.hasPHD){
					for(%n=0;%n<getWordCount(%perks);%n++){
						if(getWord(%perks,%n) $= "PHD"){
							%perks=removeWord(%perks,%n);
							break;
						}
					}
				}
				if(!isObject(%mini.NZ_DeadshotShop) || %client.hasDS){
					for(%n=0;%n<getWordCount(%perks);%n++){
						if(getWord(%perks,%n) $= "DS"){
							%perks=removeWord(%perks,%n);
							break;
						}
					}
				}
				
				if(%count=getWordCount(%perks)){
					//There is still some perks available, so let mount them a random perk! O_O
					%client.NZ_FreePerk=true; //To stop points reduction.
					%player.unmountImage(0);
					%player.mountImage("PerkBottle" @ getWord(%perks,getRandom(%count-1)) @ "Image",0);
				}
			}
		}
	}
	if(%powerup.PowerType $= "MaxAmmo"){
		for(%i=0;%i<%mini.numMembers;%i++){
			%client=%mini.member[%i];
			if(isObject(%player=%client.player) && %player.getState() !$= "Dead"){
				//Go through their inventory, and do stuff based on what weapon pack.
				%maxTools=%player.getDataBlock().maxTools;
				for(%s=0;%s<%maxTools;%s++){
					//get the item in that slot.
					if(%item=%player.tool[%s])
						%bool = NZ_GrantAmmo(%player,%item); //Give ammo of this item. (Function returns a bool cuz of other reasons.)
				}
				
				//Grenades and all
				%client.Grenades=4;
				%client.MonkeyBombs=3;
				
			}
		}
		
		%mini.play2dAll(NZ_MaxAmmoSound);
	}
	
	//Delete emitter node and powerup.
	%mini.NZ_Powerups.remove(%powerup);
	%mini.NZ_TotalPowerups--;
	
	%powerup.emitterNode.delete();
	%powerup.delete();
}
