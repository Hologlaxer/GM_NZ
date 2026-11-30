//Support for Barricade
//Function eulertoaxis
function NZ_eulerToAxis(%euler)
{
	%euler = VectorScale(%euler,$pi / 180);
	%matrix = MatrixCreateFromEuler(%euler);
	return getWords(%matrix,3,6);
}

function fxDTSBrick::breakPlank(%this){
	
	if(!isObject(%this.planks[0]) && !isObject(%this.planks[1]) && !isObject(%this.planks[2]) && !isObject(%this.planks[3]) && !isObject(%this.planks[4])){
		return;
	}
	
	%this.takePlank=false;
	
	%plank=%this.planks[getRandom(4)];
	while(!isObject(%plank)){
		%plank=%this.planks[getRandom(4)];
	}
	%plank.delete();
	
	%this.schedule(1000,"resetTake");
}
function fxDTSBrick::resetTake(%this){
	%this.takePlank=true;
}

function fxDTSBrick::repairBarricade(%this,%client){
	
	if(isObject(%this.planks[0]) && isObject(%this.planks[1]) && isObject(%this.planks[2]) && isObject(%this.planks[3]) && isObject(%this.planks[4])){
		return;
	}
	
	//Make repairing true, so there is a delay between each repair.
	%this.repairing=true;
	
	%dir=getWord(%this.rotation,3);
	%position=%this.getPosition();
	
	//Keep randomizing until a unexisting plank object is found.
	%p=getRandom(0,4);
	while(isObject(%this.planks[%p]))
		%p=getRandom(0,4);
	
	//Okay now we got a plank to replace.
	//We shall now start determining the transform for the plank.
	//First, let just see what the direction is.
	if(%dir == 0 || %dir == 180){
		//Okay, we dont have to do checking and all really. PICK ONE!
		//Based on the missing plank.
		switch(%p){
			case 0:
			    %pos=vectorAdd(%position,getRandom(-1,1)*0.1 SPC "0 0.2");
			case 1:
			    %pos=vectorAdd(%position,getRandom(-1,1)*0.1 SPC "0 1.9");
			case 2:
			    %pos=vectorAdd(%position,getRandom(-1,1)*0.1 SPC "0 1.9");
			case 3:
			    %pos=vectorAdd(%position,getRandom(-1,1)*0.1 SPC "-0.625 1.05");
			case 4:
			    %pos=vectorAdd(%position,getRandom(-1,1)*0.1 SPC "0.625 1.05");
		}
	}else{
		switch(%p){
			case 0:
			    %pos=vectorAdd(%position,"0" SPC getRandom(-1,1)*0.1 SPC "0.2");
			case 1:
			    %pos=vectorAdd(%position,"0" SPC getRandom(-1,1)*0.1 SPC "1.9");
			case 2:
			    %pos=vectorAdd(%position,"0" SPC getRandom(-1,1)*0.1 SPC "1.9");
			case 3:
			    %pos=vectorAdd(%position,"0.625" SPC getRandom(-1,1)*0.1 SPC "1.05");
			case 4:
			    %pos=vectorAdd(%position,"-0.625" SPC getRandom(-1,1)*0.1 SPC "1.05");
		}
	}
	
	//Rotation is super easy, so we dont need to worry about checking.
	//It just more of the positioning the check is...
	switch(%p){
		case 0:
			%rot=NZ_eulerToAxis("0 0" SPC %dir);
		case 1:
			%rot=NZ_eulerToAxis("18 0" SPC %dir);
		case 2:
			%rot=NZ_eulerToAxis("-18 0" SPC %dir);
		case 3:
			if(%dir == 180){
				%rot=NZ_eulerToAxis("-80 0" SPC %dir);
			}else{
				%rot=NZ_eulerToAxis("80 0" SPC %dir);
			}
		case 4:
			if(%dir == 180){
				%rot=NZ_eulerToAxis("80 0" SPC %dir);
			}else{
				%rot=NZ_eulerToAxis("-80 0" SPC %dir);
			}
	}
	
	//Make the shape yo!
	%plank=new StaticShape(){
		dataBlock=BarrierPlankShape;
	};
	%plank.setTransform(%pos SPC %rot);
	MissionCleanup.add(%plank);
	%this.planks[%p]=%plank;
	
	//Add client's score.
	if(%client.minigame.NZ_DoublePoints)
		%client.score+=20;
	else
		%client.score+=10;
	
	//Make the standard repair rate 1.5s
	%delay=1500;
	if(%client.hasSC){
		//Wait this comrade have speed cola, let make him/her repair 2x faster :D
		%delay=750;
	}
	
	//Play sound.
	serverPlay3D(NZ_BarricadeBuildSound,%plank.getPosition());
	
	%this.schedule(%delay,"resetRepair");
	
}

function fxDTSBrick::resetRepair(%this){
	%this.repairing=false;
}

function fxDTSBrick::setupPlanks(%this,%mini){
	
	%dir=getWord(%this.rotation,3);
	%position=%this.getPosition();
	
	if(%dir == 0 || %dir == 180){
		%paPos=vectorAdd(%position,getRandom(-1,1)*0.1 SPC "0 0.2");
		%pbPos=vectorAdd(%position,getRandom(-1,1)*0.1 SPC "0 1.9");
		%pcPos=vectorAdd(%position,getRandom(-1,1)*0.1 SPC "0 1.9");
		%pdPos=vectorAdd(%position,getRandom(-1,1)*0.1 SPC "-0.625 1.05");
		%pePos=vectorAdd(%position,getRandom(-1,1)*0.1 SPC "0.625 1.05");
	}else{
		%paPos=vectorAdd(%position,"0" SPC getRandom(-1,1)*0.1 SPC "0.2");
		%pbPos=vectorAdd(%position,"0" SPC getRandom(-1,1)*0.1 SPC "1.9");
		%pcPos=vectorAdd(%position,"0" SPC getRandom(-1,1)*0.1 SPC "1.9");
		%pdPos=vectorAdd(%position,"0.625" SPC getRandom(-1,1)*0.1 SPC "1.05");
		%pePos=vectorAdd(%position,"-0.625" SPC getRandom(-1,1)*0.1 SPC "1.05");
	}
	
	%paRot=NZ_eulerToAxis("0 0" SPC %dir);
	%pbRot=NZ_eulerToAxis("18 0" SPC %dir);
	%pcRot=NZ_eulerToAxis("-18 0" SPC %dir);
	if(%dir == 180){
		%pdRot=NZ_eulerToAxis("-80 0" SPC %dir);
	}else{
		%pdRot=NZ_eulerToAxis("80 0" SPC %dir);
	}
	if(%dir == 180){
		%peRot=NZ_eulerToAxis("80 0" SPC %dir);
	}else{
		%peRot=NZ_eulerToAxis("-80 0" SPC %dir);
	}
	
	%this.planks[0]=new StaticShape(){
		dataBlock=BarrierPlankShape;
	};
	%this.planks[0].setTransform(%paPos SPC %paRot);
	MissionCleanup.add(%this.planks[0]);
	
	%this.planks[1]=new StaticShape(){
		dataBlock=BarrierPlankShape;
	};
	%this.planks[1].setTransform(%pbPos SPC %pbRot);
	MissionCleanup.add(%this.planks[1]);
	
	%this.planks[2]=new StaticShape(){
		dataBlock=BarrierPlankShape;
	};
	%this.planks[2].setTransform(%pcPos SPC %pcRot);
	MissionCleanup.add(%this.planks[2]);
	
	%this.planks[3]=new StaticShape(){
		dataBlock=BarrierPlankShape;
	};
	%this.planks[3].setTransform(%pdPos SPC %pdRot);
	MissionCleanup.add(%this.planks[3]);
	
	%this.planks[4]=new StaticShape(){
		dataBlock=BarrierPlankShape;
	};
	%this.planks[4].setTransform(%pePos SPC %peRot);
	MissionCleanup.add(%this.planks[4]);
	
	//Generate our anti-player trigger zone. (Basically stop people from crawling through the barriers themselves.
	%offset = (%dir == 0 || %dir == 180 ? "-0.25 1.0 -0.1" : "-1.0 0.25 -0.1");
	%scale = (%dir == 0 || %dir == 180 ? "0.5 2 2.4" : "2 0.5 2.4");
	
	%this.AntiBarrier = new Trigger(){
		dataBlock = AntiPlayerTrigger;
		position = vectorAdd(%position,%offset);
		rotation = "0 0 1 0";
		scale = %scale;
		polyhedron = "0.0000000 0.0000000 0.0000000 1.0000000 0.0000000 0.0000000 0.0000000 -1.0000000 0.0000000 0.0000000 0.0000000 1.0000000";
		minigame = %mini;
	};
	MissionCleanup.add(%this.AntiBarrier);
	
	//Find our entry point automatically.
	%entryPoint = vectorAdd(%position,MatrixMulVector("0 0 0" SPC getWords(%this.getTransform(),3,6),"-1.5 0 0"));
	%ray = containerRaycast(%entryPoint,vectorAdd(%entryPoint,"0 0 -300"),$TypeMasks::fxBrickObjectType | $TypeMasks::StaticObjectType);
	if(%ray)
		%entryPoint = getWords(%ray,1,3);
	
	%this.entryPoint = %entryPoint;
	
}

//Preference for the mystery box.
if(isFile("Add-Ons/System_ReturnToBlockland/server.cs")){
	//Make a preferences for the variables.
	RTB_registerPref("Mystery Box Items","NZ","$Pref::NZ::MysteryBoxItems","string 1000","Gamemode_NZ","Gun",0,0,"NZ_MysteryItemsChange"); //Set Interest Variable
}else{
	$Pref::NZ::MysteryBoxItems="Gun";
}

function NZ_MysteryItemsChange(%oldValue,%newValue){
	$MysteryItems=%newValue;
	NZ_MysteryItemsUpdate();
}

function NZ_MysteryItemsUpdate(){
	
	$MysteryItems=$Pref::NZ::MysteryBoxItems;
	%count=getWordCount($MysteryItems);
	
	for(%db=0;%db<DataBlockGroup.getCount();%db++){
		%dataBlock=DataBlockGroup.getObject(%db);
		if(%dataBlock.getClassName() $= "ItemData"){
			for(%i=0;%i<%count;%i++){
				if(strReplace(getWord($MysteryItems,%i),"_"," ") $= %dataBlock.uiName){
					$MysteryItems=setWord($MysteryItems,%i,%dataBlock);
				}
			}
		}
	}
	
	//We need to get rid of any invalid items.
	for(%i=%count-1;%i>-1;%i--)
		if(!isObject(getWord($MysteryItems,%i)))
			$MysteryItems=removeWord($MysteryItems,%i);
	
}

//Mystery box.
function NZ_MysteryBoxOpen(%box){
	
	if(%box.minigame.NZ_MysteryTotal > 1 && !%box.minigame.NZ_FireSale){
		%box.count--;
	}
	%box.setDatablock(MysteryBoxOpenShape);
	
	//Play music.
	serverPlay3D(NZ_MysterySound,%box.getPosition());
	
	//Let check their inventory, eliminating all duplicates
	%weapons=$MysteryItems;
	
	%player=%box.buyer.player;
	for(%p=0;%p<%player.getDatablock().maxWeapons;%p++){
		%slotItem=%player.tool[%p];
		//GET RID OF ANY DUPLICATES!
		if(%slotItem){
			for(%i=0;%i<getWordCount(%weapons);%i++){
				if(%slotItem == getWord(%weapons,%i)){
					%weapons=removeWord(%weapons,%i);
					break;
				}
			}
		}
	}
	
	//Item randomize moment.
	if((%count=getWordCount(%weapons))){
		%box.weapon=new Item(){
			dataBlock=getWord(%weapons,getRandom(%count-1));
		};
		
		%transform=getWords(%box.getTransform(),3,6);
		%box.weapon.setTransform(vectorAdd(%box.getPosition(),"0 0 0.9") SPC %transform);
		
		if(%count > 1){
			%prevdata="";
			for(%i=0;%i<35;%i++){
				%delay=(200*%i);
				%data=getWord(%weapons,getRandom(%count-1));
				while(%data == %prevdata){
					%data=getWord(%weapons,getRandom(%count-1));
				}
				%prevdata=%data;
				if(isObject(%data)){
					%box.weapon.schedule(%delay,"setDatablock",%data);
				}
			}
		}else{
			%box.weapon.setDatablock(firstWord(%weapons));
		}
	}
	
	//Finish the sequence.
	schedule(7000,0,"NZ_MysteryBoxFinish",%box);
	
	
}


function NZ_MysteryBoxFinish(%box){
	
	if(%box.count < 0 && %box.minigame.NZ_FireSale <= 0){
		//TEDDY BEAR MUHAHAHAHA
		if(isObject(%box.weapon)){
			%box.weapon.delete();
			%box.weapon="";
		}
		NZ_preTeddyBear(%box);
		return;
	}
	
	%box.weaponReady=true;
	
	%box.close=schedule(10000,0,"NZ_MysteryBoxClose",%box);
	
}

function NZ_ResetMysteryBox(%box){
	%box.ready=true;
	%mini.MysteryBox.weaponReady=false;
}


//Pre sequence.
function NZ_preTeddyBear(%box){
	
	%pos=%box.getPosition();
	
	%transform=getWords(%box.getTransform(),3,6);
	%teddy = new StaticShape(){
		dataBlock=TeddyBearShape;
		scale="0.1 0.1 0.1"; //Some reason ZeUberMedic made the teddy way too large.
	};
	MissionCleanup.add(%teddy);
	%teddyPos=vectorAdd(%pos,"0 0 0.45");
	%teddy.setTransform(%teddyPos SPC %transform);
	
	//Animation for the bear to start floating.
	for(%i=0;%i<50;%i++){
		%delay=2000+(%i*50);
		%teddyPos=vectorAdd(%teddyPos,"0 0 0.2");
		%teddy.schedule(%delay,"setTransform",%teddyPos SPC %transform);
	}
	%teddy.schedule(4450,"delete");
	
	serverPlay3D(NZ_SamanthaLaugh,%pos);
	schedule(6000,0,"serverPlay3D",NZ_ByeBye,%pos);
	
	schedule(12000,0,"NZ_TeddyBear",%box);
	
}

//After sequence.
function NZ_TeddyBear(%box){
	
	%mini=%box.minigame;
	
	if(!isObject(%mini)){
		return;
	}
	
	%prevSpawn=%box.prevSpawn;
	
	if(isObject(%box.light))
		%box.light.delete();
	
	%box.delete();
	%mini.MysteryBox="";
	
	//Replace the box with a teddy bear, heheheh.
	%teddy=new StaticShape(){
		datablock=TeddyBearShape;
		scale="0.1 0.1 0.1";
	};
	MissionCleanup.add(%teddy);
	%teddy.setTransform(%prevSpawn.getTransform());
	%prevSpawn.teddy=%teddy;
	%prevSpawn.MysteryBox="";
	
	%location=%mini.NZ_BoxLocations.getObject(getRandom(%mini.NZ_MysteryTotal-1));
	while(%prevSpawn == %location)
		%location=%mini.NZ_BoxLocations.getObject(getRandom(%mini.NZ_MysteryTotal-1));
	
	%boxBase=new StaticShape(){
		datablock=MysteryBoxCloseShape;
		minigame=%mini;
		ready=true;
		weaponReady=false;
		weapon="";
		buyer="";
		count=getRandom(8,15);
		prevSpawn=%location;
	};
	MissionCleanup.add(%boxBase);
	%location.MysteryBox = %mini.MysteryBox = %boxBase;
	%boxBase.setTransform(%location.getTransform());
	
	//we need to create a light object.
	%boxBase.light=new fxLight(){
		datablock=NZ_BoxLight;
		position=%boxBase.getPosition();
	};
	MissionCleanup.add(%boxBase.light);
	
	if(isObject(%location.teddy))
		%location.teddy.delete();
	
}


function NZ_MysteryBoxClose(%box){
	%box.setDatablock(MysteryBoxCloseShape);
	%box.buyer="";
	%box.weaponReady=false;
	if(isObject(%box.weapon)){
		%box.weapon.delete();
	}
	%box.weapon="";
	schedule(1500,0,"NZ_ResetMysteryBox",%box);
}



package NZPackage
{	 
    //Handle the robot spawn and checkpoints bricks
    function serverCmdPlantBrick(%client)
    {
        if(isObject(%client) && isObject(%client.player.tempBrick) && %client.player.tempBrick.getDatablock().getName() $= "NZ_ZombieSpawn" && !%client.isAdmin) return;
   	    if(isObject(%client) && isObject(%client.player.tempBrick) && %client.player.tempBrick.getDatablock().getName() $= "NZ_ZombieNode" && !%client.isAdmin) return;
	    if(isObject(%client) && isObject(%client.player.tempBrick) && %client.player.tempBrick.getDatablock().getName() $= "NZ_ZombieBarrier" && !%client.isAdmin) return;
        Parent::serverCmdPlantBrick(%client);
    }
	
	//Handle items not being picked up if in NZ mini.
	function armor::onCollision(%data,%this,%col,%vec,%vel)
	{
		if(%col.getClassName() $= "Item" && getMinigameFromObject(%this).isNZ)
		{
			return 0;
		}
		return Parent::onCollision(%data,%this,%col,%vec,%vel);
	}
  
    function fxDTSBrick::onPlant(%this,%client)
    {
        Parent::onPlant(%this,%client);
        if(%this.getDataBlock() == NZ_ZombieSpawn.getId())
        {
			%this.isEnabled=true;
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDatablock() == NZ_HellHoundSpawn.getId()){
			%this.isEnabled=true;
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
		}
		if(%this.getDataBlock().isNZNode)
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_ZombieBarrier.getId())
        {
			%this.repairing=false;
			%this.takePlank=true;
			%this.isEnabled=true;
			%this.setRendering(0);
			%this.setColliding(0);
        }
		if(%this.getDataBlock() == NZ_ItemStore.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_Juggernog.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_Doubletap.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_Speedcola.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_Quickrevive.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_Mulekick.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_Deadshot.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_PHDFlopper.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_StaminUp.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_PackAPunch.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_DoorStore.getId()){
			%this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
		}
		if(%this.getDataBlock() == NZ_BowieKnifeStore.getId()){
			%this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
		}
		if(%this.getDataBlock() == NZ_MysteryBoxLocation.getId() || %this.getDataBlock() == NZ_MysteryBoxStart.getId()){
			%this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
		}
		if(%this.getDataBlock() == NZ_TeddyBear.getId()){
			%this.setRendering(0);
			%this.setColliding(0);
		}
		if(%this.getDataBlock() == NZ_Cushion1x1f.getId()){
			%this.setRendering(0);
			%this.setColliding(0);
			%this.setRaycasting(0);
		}
    }
  
    function fxDTSBrick::onLoadPlant(%this)
    {
        Parent::onLoadPlant(%this);
        if(%this.getDataBlock() == NZ_ZombieSpawn.getId())
        {
			%this.isEnabled=true;
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDatablock() == NZ_HellHoundSpawn.getId()){
			%this.isEnabled=true;
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
		}
		if(%this.getDataBlock().isNZNode)
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_ZombieBarrier.getId())
        {
			%this.repairing=false;
			%this.takePlank=true;
			%this.isEnabled=true;
			%this.setRendering(0);
			%this.setColliding(0);
        }
		if(%this.getDataBlock() == NZ_ItemStore.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_Juggernog.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_Doubletap.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_Speedcola.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_Quickrevive.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_PackAPunch.getId())
        {
            %this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
        }
		if(%this.getDataBlock() == NZ_DoorStore.getId()){
			%this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
		}
		if(%this.getDataBlock() == NZ_BowieKnifeStore.getId()){
			%this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
		}
		if(%this.getDataBlock() == NZ_MysteryBoxLocation.getId() || %this.getDataBlock() == NZ_MysteryBoxStart.getId()){
			%this.setRendering(0);
            %this.setColliding(0);
			%this.setRaycasting(0);
		}
		if(%this.getDataBlock() == NZ_TeddyBear.getId()){
			%this.setRendering(0);
			%this.setColliding(0);
		}
		if(%this.getDataBlock() == NZ_Cushion1x1f.getId()){
			%this.setRendering(0);
			%this.setColliding(0);
			%this.setRaycasting(0);
		}
    }
	
	function fxDTSBrick::onRemove(%this){
		
		//Even if a minigame not there or whatever, better safe than sorry.
		for(%i=0;%i<5;%i++){
			if(isObject(%plank=%this.planks[%i])){
				%plank.delete();
			}
		}
		
		if(isObject(%this.AntiBarrier))
			%this.AntiBarrier.delete();
		
		Parent::onRemove(%this);
	}
	
	function fxDTSBrick::delete(%this){
		
		for(%i=0;%i<5;%i++){
			if(isObject(%plank=%this.planks[%i])){
				%plank.delete();
			}
		}
		
		if(isObject(%this.AntiBarrier))
			%this.AntiBarrier.delete();
		
		Parent::delete(%this);
	}
	
	function Slayer_MinigameSO::victoryCheck_lives(%mini)
	{
        //%parent = parent::victoryCheck_lives(%mini);
        if(%mini.mode $= "NZ" && %mini.isResetting == 0)
        {
			%playercount = %mini.numMembers;
            for(%i=0;%i<%mini.numMembers;%i++)
            {
                %player = %mini.member[%i];
                if(%player.getLives() < 1 && %player.Dead()) %playercount--;
            }
			
            if(%playercount < 1)
                return 0;
			
            return -1;
        }
        return parent::victoryCheck_lives(%mini);
    }
  
    function minigameCanDamage(%obj1,%obj2){
	  
  	    //Get minigame from both objects.
  	    %mini1=getMinigameFromObject(%obj1);
	    %mini2=getMinigameFromObject(%obj2);
	  
	    //If both minigame is same, must mean objects are in same minigame.
	    if(%mini1 == %mini2){
		    //is the minigame mvm?
		    if(%mini1.isNZ){
				
				if(%obj1 != %obj2.client){
					if(%obj1.isNaziZombie && %obj2.isNaziZombie){
						return false;
					}
					if(!%obj1.isNaziZombie && !%obj2.isNaziZombie){
						return false;
					}
				}
				//Only damage the player itself if they are not down!
				return true;
		    }
	    }
		
	    Parent::minigameCanDamage(%obj1,%obj2);
    }
	
	
	//This impact function will handle the PHD flopper's effect.
	function Armor::onImpact(%this, %obj, %col, %vel, %speed) 
	{
		
		if(%obj.getClassName() $= "Player"){
			
			if(%obj.client.hasPHD){
				//Negate fall damage.
				%speed=0; //By making speed 0 so no damage.
				
				if(%obj.isCrouched()){
					//If they are also crouching, LET BLOW THEM ALL! (Not sexually ffs)
					%proj=new Projectile(){
						datablock=PHDProjectile;
						client=%obj.client;
						sourceObject=%obj;
						initialPosition=%obj.getPosition();
						initialVelocity="0 0 0";
						scale=%obj.getScale();
					};
					MissionCleanup.add(%proj);
					%proj.explode();
				}
			}else{
				//They don't have PHD, but at least let see if they are landing where there may be cushion bricks.
				%pos=vectorAdd(%obj.getPosition(),"0 0 0.6");
				if(%ray=containerRaycast(%pos,vectorAdd(%pos,"0 0 -1.2"),$TypeMasks::fxBrickAlwaysObjectType))
					if(firstWord(%ray).getDataBlock() == NZ_Cushion1x1f.getId())
						%speed=0;
			}
		}
		
		parent::onImpact(%this, %obj, %col, %vel, %speed);
	}
	
	//This is to support the functionality of creating crawlers with explosive base damage.
	function ProjectileData::radiusDamage(%this, %obj, %col, %distanceFactor, %pos, %damageAmt)
	{
		//validate distance factor
		if(%distanceFactor <= 0)
			return;
		else if(%distanceFactor > 1)
			%distanceFactor = 1;

		%damageAmt *= %distanceFactor;

		if(%damageAmt)
		{
			//use default damage type if no damage type is given
			%damageType = $DamageType::Radius;
			if(%this.RadiusDamageType)
				%damageType = %this.RadiusDamageType;
			
			if(isObject(%mini=getMinigameFromObject(%col)) && %mini.isNZ){
				if(%col.isNaziZombie && %col.inside){
					%maxHealth=%mini.NZ_BaseHealth+(%mini.NZ_HealthInc*(%mini.Round-1));
					
					%scale=100/%maxHealth;
					%level=%col.getDamageLevel() + (%damageAmt * %scale);
					
					if(75 <= %level && %level < 100){
						if(getWord(%pos,2) <= getWord(%col.getHackPosition(),2)){
							//CRAWLER TIME!
							%col.NZ_CreateCrawler();
						}
					}
				}	
			}
			
			%col.damage(%obj, %pos, %damageAmt, %damageType);

			//burn the player?
			if(%this.explosion.playerBurnTime > 0)
			{
				if(%col.getType() & ($TypeMasks::PlayerObjectType | $TypeMasks::CorpseObjectType))
				{
					//check for vehicle protection from burning
					%doBurn = true;
					if(%col.isMounted())
					{
					%mountData = %col.getObjectMount().getDataBlock();
					if(%mountData.protectPassengersBurn)
					  %doBurn = false;
					}

					if(%doBurn)
						%col.burn(%this.explosion.playerBurnTime * %distanceFactor);
				}  
			}
		}
	}
	
    function Armor::Damage(%this,%obj,%sourceObject,%pos,%damage,%damageType){
		
		if(isObject(%mini=getMinigameFromObject(%obj)) && %mini.isNZ){
			
			
			if(%obj.getState() !$= "Dead"){
				
				if(%obj.isNaziZombie){
					//Okay victim is zombie.
					%obj.lastShooter=%sourceObject.client;
					%obj.lastDamageType=%damageType; //This is to determine melee, explosive or ranged.
					%obj.lastHit = %pos; //This to record where the zombie was last shot at, use to determine if it was a headshot or not.
					
					%score=%mini.NZ_DmgPoints;
					if(%mini.NZ_DoublePoints)
						%score*=2;
					
					%obj.lastShooter.score+=%score;
					
					%maxHealth=%mini.NZ_BaseHealth+(%mini.NZ_HealthInc*(%mini.Round-1));
					
					%scale=100/%maxHealth;
					
					if(%obj.isHellHound)
						%scale*=1.25;
					
					//Scale the damage.
					%damage*=%scale;
					
					//Is it insta kill though?
					if(%mini.NZ_InstaKill || %obj.isNuked)
						%damage=999999999; //INSTA KILL!!!!
					
				}else{
					
					if(%obj == %sourceObject.sourceObject && %obj.client.hasPHD)
						return;
					
					if(%obj.isMonkeyBomb)
						return;
					
					%damage *= (%obj.isCrouched() ? 0.5 : 1.0);
					
					//Okay victim is player.
					if(!%obj.client.Downed){
						
						if(%obj.getDamageLevel() + %damage >= %obj.getDatablock().maxDamage){
							
							//set up the revive.
							
							if(isEventPending(%obj.regenerating))
								cancel(%obj.regenerating);
							
							%hasSoloQR = (%mini.numMembers == 1 && %obj.client.hasQR);
							
							%obj.client.Downed=true;
							%obj.playThread(0,sit);
							%obj.NZ_RemovePerks();
							%obj.changeDatablock(NZ_PlayerReviveArmor);
							%obj.setHealth(99);
							%obj.NZ_ReviveLoop();
							
							//Okay time to announce that this player went down.
							if(!%hasSoloQR){
								for(%i=0;%i<%mini.numMembers;%i++)
									messageClient(%mini.member[%i],'',"\c6" @ %obj.client.name @ " need to be revived!");
							}else{
								centerPrint(%obj.client,"<color:ffffff><font:Arial Bold:22><br><br><br><br><br><br>Reviving...",3);
								%obj.schedule(3000,"NZ_Revive");
							}
							
							//Return no damage.
							return;
						}
					}else if((%obj == %sourceObject.sourceObject && %damageType != 1) || %sourceObject.sourceObject.isNaziZombie){
						return;
					}
				}
			}
		}
		
		Parent::Damage(%this,%obj,%sourceObject,%pos,%damage,%damageType);
		
	}
	
	function Armor::onDisabled(%this,%obj,%a,%b,%c,%d,%e,%f){
		
		if(isObject(%mini=getMinigameFromObject(%obj)) && %mini.isNZ){
			if(%obj.isNaziZombie){
				//Play a random death sound.
				if(%obj.isHellHound){
					%sound="NZ_HHDeath" @ getRandom(6);
					
					%allDead=true;
					for(%i=%mini.NaziZombies.getCount()-1;%i>-1;%i--){
						%dog=%mini.NaziZombies.getObject(%i);
						
						if(%dog == %obj)
							continue; //It will be dead soon.
						
						if(%dog.getState() !$= "Dead"){
							%allDead=false;
							break;
						}
					}
					
					if(%mini.ZombieCount < 1 && %allDead){
						
						%pos=%obj.getEyePoint();
						
						%ray=containerRaycast(%pos,vectorAdd(%pos,"0 0 -300"),$TypeMasks::fxBrickObjectType | $TypeMasks::TerrainObjectType);
						if(%ray)
							%pos=vectorAdd(getWords(%ray,1,3),"0 0 1.2");
						
						if(getRandom(2))
							NZ_DropPowerup(%pos,5,%mini); //MAX AMMO!
						else
							NZ_DropPowerup(%pos,6,%mini); //PERK BOTTLE!
						
					}
					
				}else{
					%sound="NZ_ZombieDeath" @ getRandom(10);
				}
				serverPlay3D(%sound,%obj.getHackPosition());
				//Add score.
				
				if(%obj.lastDamageType == $DamageType::NZKnife){
					%score=(%mini.NZ_KillMeleePoints-%mini.NZ_DmgPoints);
				}else{
					if(%obj.isHellHound){
						%score=(%mini.NZ_KillPoints-%mini.NZ_DmgPoints);
					}else{
						//See if it is a headshot?
						%shouldersZ = (getWord(%obj.getPosition(),2) + (1.8 * getWord(%obj.getScale(),2) * (%obj.isCrouched() ? 0.5 : 1.0)));
						%score = (getWord(%obj.lastHit,2) > %shouldersZ ? %mini.NZ_HeadshotKillPoints : %mini.NZ_KillPoints) - %mini.NZ_DmgPoints;
					}
				}
				
				if(%mini.NZ_DoublePoints)
					%score*=2;
				
				//Increase the kills count cuz leaderboard shit.
				%obj.lastShooter.slyr_kills++;
				//Increase their score.
				%obj.lastShooter.score+=%score;
				//If their path simset still exist, delete.
				//%obj.path.delete();
				//Remove from list.
				%mini.NaziZombies.remove(%obj);
				
				//Powerup?
				if(%obj.inside){
					if(getRandom(1,100) <= %mini.NZ_PowerupChance){
						%pos=%obj.getEyePoint();
						
						%ray=containerRaycast(%pos,vectorAdd(%pos,"0 0 -300"),$TypeMasks::fxBrickObjectType | $TypeMasks::TerrainObjectType);
						if(%ray)
							%pos=vectorAdd(getWords(%ray,1,3),"0 0 1.2");
						
						NZ_DropPowerup(%pos,getRandom(5),%mini); //Random powerup.
					}
				}
				
			}
		}
		
		Parent::onDisabled(%this,%obj,%a,%b,%c,%d,%e,%f);
	}
	
	function Armor::onTrigger(%this,%player,%slot,%val){
		if(%player.getState() !$= "Dead"){
			%datablock=%player.getDataBlock();
			if(%datablock.isNZDatablock){
				if(%slot == 4){
					%player.interact = %val;
					%player.lastInteract = getSimTime();
					if(%val){
						if(!%player.getMountedImage(0) && getSimTime()-1000 > %player.lastStab){
							%player.lastStab=getSimTime();
						
							if(%player.client.hasBowieKnife){
								%player.mountImage(NZBowieKnifeImage,0);
							}else{
								%player.mountImage(NZKnifeImage,0);
							}
						}
						
						//Raycast time.
						if(%ray=firstWord(containerRaycast(%player.getEyePoint(),vectorAdd(%player.getEyePoint(),vectorScale(%player.getEyeVector(),2)),$TypeMasks::fxBrickObjectType))){
							if(%ray.getDataBlock() == NZ_TeddyBear.getId() && %ray.isEnabled){
								//Disable this easter egg teddy.
								%ray.isEnabled=false;
								//Make it disappear.
								%ray.teddy.hideNode("ALL");
							}
						}
					}
				}
			}
		}
		Parent::onTrigger(%this, %player, %slot, %val);
	}
	
	function servercmdLight(%client){
		
		if(isObject(%player=%client.player) && %player.getState() !$= "Dead"){
			if(%player.getDatablock().isNZDatablock){
				if(!%player.getMountedImage(0) && !%client.Downed){
					if(%client.hasMonkeyBomb && %client.MonkeyBombs){
						//Equip them with monkey bomb!
						%player.mountImage(NZ_MonkeyBombImage,0);
						return;
					}else if(!%client.hasMonkeyBomb && %client.Grenades){
						//Equip with grenade!
						%player.mountImage(NZ_GrenadeImage,0);
						return;
					}
				}
			}
		}
		
		Parent::servercmdLight(%client);
	}
	
	function Armor::onDamage(%this,%obj,%dmg){
		
		Parent::onDamage(%this,%obj,%dmg);
		if(%this.isNZDatablock){
			if(%dmg){
				if(isEventPending(%obj.regenerating)){
					cancel(%obj.regenerating);
				}
				if(%obj.getState() !$= "Dead"){
					%delay=3000;
					if(%obj.client.hasQR){
						%delay=1500; //Make player having quick revive regenerate 2x faster.
					}
					%obj.regenerating=%obj.schedule(%delay,"NZ_Regenerating");
				}
			}
		}
	}
	
	function Player::changeDatablock(%this,%data,%client){
		
		%currData=%this.getDatablock().getName();
		if(%currData $= "NZ_PlayerJugArmor"){
			if(%data.getName() $= "NZ_PlayerStaminArmor"){
				%data=NZ_PlayerStaminJugArmor;
			}
			if(%data.getName() $= "NZ_PlayerMuleArmor"){
				%data=NZ_PlayerJugMuleArmor;
			}
		}
		if(%currData $= "NZ_PlayerStaminArmor"){
			if(%data.getName() $= "NZ_PlayerJugArmor"){
				%data=NZ_PlayerStaminJugArmor;
			}
			if(%data.getName() $= "NZ_PlayerMuleArmor"){
				%data=NZ_PlayerStaminMuleArmor;
			}
		}
		if(%currData $= "NZ_PlayerMuleArmor"){
			if(%data.getName() $= "NZ_PlayerJugArmor"){
				%data=NZ_PlayerJugMuleArmor;
			}
			if(%data.getName() $= "NZ_PlayerStaminArmor"){
				%data=NZ_PlayerStaminMuleArmor;
			}
		}
		
		//finalize.
		if(%currData $= "NZ_PlayerJugMuleArmor"){
			if(%data.getName() $= "NZ_PlayerStaminArmor"){
				%data=NZ_PlayerStaminJugMuleArmor;
			}
		}
		if(%currData $= "NZ_PlayerStaminJugArmor"){
			if(%data.getName() $= "NZ_PlayerMuleArmor"){
				%data=NZ_PlayerStaminJugMuleArmor;
			}
		}
		if(%currData $= "NZ_PlayerStaminMuleArmor"){
			if(%data.getName() $= "NZ_PlayerJugArmor"){
				%data=NZ_PlayerStaminJugMuleArmor;
			}
		}
		
		if(%data != %this.getDatablock() && %data.maxTools != %this.client.lastMaxTools)
		{
			%this.client.lastMaxTools = %data.maxTools;
			commandToClient(%this.client,'PlayGui_CreateToolHud',%data.maxTools);
		}
		
		Parent::changeDatablock(%this,%data,%client);
	}
};
activatepackage(NZPackage);


//Create an event to toggle whether the zombie spawn is enabled or not.
function fxDTSBrick::ToggleNZState(%this,%toggle,%client){
	if(isObject(%this.group)){
		%this.group.isEnabled=%toggle;
	}else{
		%this.isEnabled=%toggle;
	}
}
registerOutputEvent(fxDTSBrick, "ToggleNZState", "bool", 0);

function fxDTSbrick::NZ_onDoorBought(%brick,%client){
	$inputTarget_["Self"] = %brick; //Allow player to event brick
	$inputTarget_["Player"] = %client.player; //Player
	$inputTarget_["Bot"] = %brick.vehicle; //Bot
	$inputTarget_["Client"] = %client; //Client sided
	$inputTarget_["Minigame"] = getMinigameFromObject(%client); //Minigame
	%brick.processInputEvent("NZ_onDoorBought",%client); //Execute the input.
}
registerInputEvent("fxDTSbrick","NZ_onDoorBought","Self fxDTSbrick" TAB "Player Player" TAB "Bot Bot" TAB "Client GameConnection" TAB "Minigame Minigame");


//Okay this is basically setraycasting, setrendering, and setcolliding but NZ.
//Cuz for some fucking reason when I am trying to do onminigamereset self setcolliding it just clears...
function fxDTSbrick::NZ_setRendering(%brick,%state,%client){
	%brick.setRendering(%state);
}
registerOutputEvent("fxDTSbrick","NZ_setRendering","bool");

function fxDTSbrick::NZ_setColliding(%brick,%state,%client){
	%brick.setColliding(%state);
}
registerOutputEvent("fxDTSbrick","NZ_setColliding","bool");

function fxDTSbrick::NZ_setRaycasting(%brick,%state,%client){
	%brick.setRaycasting(%state);
}
registerOutputEvent("fxDTSbrick","NZ_setRaycasting","bool");

//easter egg triggering event.
function fxDTSbrick::NZ_onEEComplete(%brick,%client){
	$inputTarget_["Self"] = %brick; //Allow player to event brick
	$inputTarget_["Player"] = %client.player; //Player
	$inputTarget_["Bot"] = %brick.vehicle; //Bot
	$inputTarget_["Client"] = %client; //Client sided
	$inputTarget_["Minigame"] = getMinigameFromObject(%client); //Minigame
	%brick.processInputEvent("NZ_onDoorBought",%client); //Execute the input.
}
registerInputEvent("fxDTSbrick","NZ_onEEComplete","Self fxDTSbrick" TAB "Player Player" TAB "Bot Bot" TAB "Client GameConnection" TAB "Minigame Minigame");
