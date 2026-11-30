//AI FUNCTION NIGGA
//$validBarricades=new SimSet();
function CreateNaziZombie(%mini){
	
	//First of all we need to see if we got a valid target to spawn around to.
	%targetCount=0;
	for(%i=0;%i<%mini.numMembers;%i++){
		if(!%mini.member[%i].Downed && isObject(%player=%mini.member[%i].player)){
			%targets[%targetCount]=%player;
			%targetCount++;
		}
	}
	
	if(!%targetCount)
		return; //We got no target, they are all dead or down, do not spawn.
	
	//Pick our random target.
	%target=%targets[getRandom(%targetCount-1)];
	%targetPos=%target.getPosition();
	
	//Alright time to gather our potential spawn positions.
	%spawnCount=0;
	for(%i=0;%i<%mini.NZ_TotalSpawns;%i++){
		%spawn=%mini.NZ_SpawnNodes.getObject(%i);
		if(%spawn.isEnabled){
			%spawns[%spawnCount]=%spawn;
			%spawnCount++;
		}
	}
	
	if(!%spawnCount)
		return; //We got no spawn available to use, forget spawning.
	
	%threshold=0;
	for(%s=0;%s<%spawnCount;%s++){
		%minDist=999999999;
		%closest="";
		for(%i=0;%i<%spawnCount;%i++){
			%dist=NZ_Distance(%targetPos,%spawns[%i].getPosition());
			if(%dist < %minDist && %dist > %threshold){
				%closest=%spawns[%i];
				%minDist=%dist;
			}
		}
		%threshold=%minDist;
		%potential[%s]=%closest;
	}
	
	
	%index=0;
	while(getRandom(getRandom(1,2)) && %index < %spawnCount-1)
		%index++;
	
	//WE ARE READY! :D NOW LET FUCKING SPAWN IT MOTHA FUCKA
	%zombie=new AIPlayer(){
		dataBlock=PlayerNaziZombie;
		position=%potential[%index].getPosition();
		minigame=%mini;
		isNaziZombie=true;
		isHellHound=false;
		inside=false; //For powerup reasons.
		isNuked=false;
		hType="enemy";
		target="";
		updateTick=1;
		updateTarget=4;
		stuckThreshold=60; //15 seconds.
	};
	MissionCleanup.add(%zombie);
	%zombie.setMoveSlowdown(false);
	%zombie.client=%zombie;
	
	//Setup the path simset.
	//%zombie.path=new SimSet();
	//MissionCleanup.add(%zombie.path);
	
	//APPEARANCE... NOW
	//Apply the base avatar, then override if robot needs extra.
	%zombie.setNodeColor(headskin,"0.5 0.5 0.5 1");
	%zombie.setNodeColor(rHand,"0.5 0.5 0.5 1");
	%zombie.setNodeColor(lHand,"0.5 0.5 0.5 1");
	%zombie.setNodeColor(rArm,"0.2 0.2 0.2 1");
	%zombie.setNodeColor(lArm,"0.75 0.0 0.0 1");
	%zombie.setNodeColor(rShoe,"0.1 0.1 0.1 1");
	%zombie.setNodeColor(lShoe,"0.1 0.1 0.1 1");
	%zombie.setNodeColor(pants,"0.2 0.2 0.2 1");
	%zombie.setNodeColor(chest,"0.2 0.2 0.2 1");
	
	//Extra, such as what kinda of hat? and perhaps armor and pads.
	%acc=getRandom(2);
	if(!%acc){
		%zombie.setNodeColor("copHat","0.2 0.2 0.2 1");
		%zombie.unHideNode("copHat");
	}else if(%acc == 1){
		%zombie.setNodeColor("helmet","0.2 0.2 0.2 1");
		%zombie.unHideNode("helmet");
	}
	
	//while($validBarricades.getCount()){
	//	$validBarricades.remove($validBarricades.getObject(0));
	//}
	
	%validBarriersTotal=0;
	for(%i=0;%i<%mini.NZ_TotalBarricades;%i++){
		%barricade=%mini.NZ_Barricades.getObject(%i);
		if(isObject(%barricade) && %barricade.isEnabled){
			if(firstWord(containerRaycast(%zombie.getEyePoint(),%barricade.getPosition(),$TypeMasks::fxBrickObjectType)) == %barricade){
				%validBarriers[%validBarriersTotal]=%barricade;
				%validBarriersTotal++;
			}
		}
	}
	
	if(!%validBarriersTotal){
		//Not valid, let just respawn the zombie.
		%mini.ZombieCount++;
		%zombie.delete();
		return;
	}
	
	%zombie.barricade=%validBarriers[getRandom(%validBarriersTotal-1)];
	%zombie.entry=%zombie.barricade.entryPoint;
	
	//Setup their speed. (So are they slow since it is not round 7 yet)
	if(%mini.Round < 7){
		//It is less than round 7 so set them to non sprint mode.
		//halve speed basically.
		%zombie.setMaxForwardSpeed(%zombie.getMaxForwardSpeed()*0.5);
		%zombie.setMaxSideSpeed(%zombie.getMaxSideSpeed()*0.5);
		%zombie.setMaxBackwardSpeed(%zombie.getMaxBackwardSpeed()*0.5);
		%zombie.setMaxCrouchForwardSpeed(%zombie.getMaxCrouchForwardSpeed()*0.5);
		%zombie.setMaxCrouchSideSpeed(%zombie.getMaxCrouchSideSpeed()*0.5);
		%zombie.setMaxCrouchBackwardSpeed(%zombie.getMaxCrouchBackwardSpeed()*0.5);
	}
	
	//Make them raise hands in a hug.
	%zombie.mountImage(NZ_ZombieArmsImage,0);
	
	//Add it to NaziZombies Group.
	%mini.NaziZombies.add(%zombie);

	%zombie.NZ_preLoop();
	
	%zombie.NZ_NoiseMaking();
}

//Hell Hound
function preCreateHellHound(%mini){
	
	//First of all we need to see if we got a valid target to spawn around to.
	%targetCount=0;
	for(%i=0;%i<%mini.numMembers;%i++){
		if(!%mini.member[%i].Downed && isObject(%player=%mini.member[%i].player)){
			%targets[%targetCount]=%player;
			%targetCount++;
		}
	}
	
	if(!%targetCount)
		return; //We got no target, they are all dead or down, do not spawn.
	
	//Pick our random target.
	%target=%targets[getRandom(%targetCount-1)];
	%targetPos=%target.getPosition();
	
	//Alright time to gather our potential spawn positions.
	%spawnCount=0;
	for(%i=0;%i<%mini.NZ_TotalHellSpawns;%i++){
		%spawn=%mini.NZ_HellSpawnNodes.getObject(%i);
		if(%spawn.isEnabled){
			%spawns[%spawnCount]=%spawn;
			%spawnCount++;
		}
	}
	
	if(!%spawnCount)
		return; //We got no spawn available to use, forget spawning.
	
	%threshold=0;
	for(%s=0;%s<%spawnCount;%s++){
		%minDist=999999999;
		%closest="";
		for(%i=0;%i<%spawnCount;%i++){
			%dist=NZ_Distance(%targetPos,%spawns[%i].getPosition());
			if(%dist < %minDist && %dist > %threshold){
				%closest=%spawns[%i];
				%minDist=%dist;
			}
		}
		%threshold=%minDist;
		%potential[%s]=%closest;
	}
	
	
	%index=0;
	while(getRandom(getRandom(1,2)) && %index < %spawnCount-1)
		%index++;
	
	%spawnPos=%potential[%index].getPosition();
	
	%emitter=new ParticleEmitterNode(){
		datablock=genericEmitterNode;
		emitter=HHSpawnEmitter;
	};
	MissionCleanup.add(%emitter);
	
	%emitter.setTransform(vectorAdd(%spawnPos,"0 0 0.5"));
	
	%emitter.schedule(1000,"delete");
	
	serverPlay3D("NZ_HHStrike",vectorAdd(%spawnPos,"0 0 0.5"));
	
	schedule(1000,0,"CreateHellHound",%mini,%spawnPos);

}
function CreateHellHound(%mini,%spawnPos){
	
	//WE ARE READY! :D NOW LET FUCKING SPAWN IT MOTHA FUCKA
	%zombie=new AIPlayer(){
		dataBlock=PlayerHellHound;
		position=%spawnPos;
		minigame=%mini;
		isNaziZombie=true;
		isHellHound=true;
		isNuked=false;
		hType="enemy";
		target="";
		updateTick=1;
		updateTarget=4;
		stuckThreshold=60; //15 seconds.
	};
	MissionCleanup.add(%zombie);
	%zombie.setMoveSlowdown(false);
	%zombie.client=%zombie;
	
	//APPEARANCE... NOW
	
	//Apply the base avatar, then override if robot needs extra.
	%zombie.setNodeColor("ALL","0.2 0.2 0.2 1");
	
	//Setup the path simset.
	//%zombie.path=new SimSet();
	%zombie.pathCount=0;
	//MissionCleanup.add(%zombie.path);
	
	//Make them raise hands in a hug.
	%zombie.mountImage(NZ_HHBiteImage,0);
	
	//Add it to NaziZombies Group.
	%mini.NaziZombies.add(%zombie);
	
	//Play sound.
	serverPlay3D("NZ_HHSpawn" @ getRandom(1),%zombie.getHackPosition());
	
	%zombie.NZ_NoiseMaking();
	
	%zombie.NZ_MainLoop();
	
}


function AIPlayer::NZ_preLoop(%this){
	
	if(isObject(%this) && %this.getState() !$= "Dead"){
	
		%plankCount=0;
		for(%i=0;%i<5;%i++)
			if(isObject(%this.barricade.planks[%i]))
				%plankCount++;
		
		%pos=%this.getPosition();
		%barrierPos=%this.barricade.getPosition();
		
		%distance=NZ_Distance(%pos,%barrierPos);
		
		if(%plankCount)
			%this.setCrouching(0);
		else if(%distance <= 1.5625)
			%this.setCrouching(1);
		
		%testStuck=false;
		
		if(%plankCount){
			
			%delay=1500;
			if(%this.minigame.Round >= 7)
				%delay=750;
			
			%this.setMoveDestination(%barrierPos);
			
			if(%distance <= 2.25){
				
				if(%this.barricade.takePlank){
					%this.barricade.breakPlank();
					%this.playThread(2,"activate2");
				}
				
			}else{
				%testStuck=true;
			}
			
		}else{
			%delay=1000;
			
			if(%distance > 4){
				%this.setMoveDestination(%barrierPos);
			}else{
				%this.setMoveDestination(%this.entry);
				
				//Detect faster.
				%delay=500;
				
				if(NZ_Distance(%pos,%this.entry) <= 1){
					%this.setCrouching(0);
					%this.inside=true;
					%this.NZ_MainLoop();
					return;
				}else{
					%testStuck=true;
				}
				
			}
			
		}
		
		if(%testStuck){
			if(vectorLen(%this.getVelocity()) <= 0.5){
				%this.stuckThreshold--;
				if(%this.stuckThreshold <= 0){
					%this.minigame.ZombieCount++;
					%this.delete();
					return;
				}
			}else{
				%this.stuckThreshold=10;
			}
		}
	
		%this.schedule(%delay,"NZ_preLoop");
	}
}


function AIPlayer::NZ_MainLoop(%this){
	
	if(isObject(%this) && %this.getState() !$= "Dead"){
		
		//First do target handling.
		if(!%this.updateTarget)
			%this.updateTarget=4;
		else
			%this.updateTarget--;
		
		if(!isObject(%this.target) || %this.target.getState() $= "Dead" || %this.target.client.Downed || !%this.updateTarget)
			%this.NZ_GetClosestTarget();
		
		//Only do pathfinding and navigating if we got a target.
		if(isObject(%this.target) && %this.target.getState() !$= "Dead" && !%this.target.client.Downed){
			
			%pos=%this.getPosition(); //This position gets used alot...
			
			//Only attempt to  do unstuck code nonsense, when the zombie have a target to follow.
			//Any other cases like no targets is meaningless cuz why would you be stuck if you ain't following.
			//If the zombie is 24+ studs away, allow threshold testing, otherwise the target can just kill them likely.
			if(NZ_Distance(%pos,%this.target.getPosition()) > 144){
				if(vectorLen(%this.getVelocity()) <= 0.5){
					%this.stuckThreshold--;
					if(%this.stuckThreshold <= 0){
						%this.minigame.ZombieCount++;
						%this.delete();
						return;
					}
				}else{
					%this.stuckThreshold=20;
				}
			}
			
			//Get the count of it's path simset.
			if(%this.pathCount){
				
				//Only start doing the actual pathfinding if we do have a count. (size not being 0)
				
				if(!%this.updateTick){
					%this.updateTick=2;
					if(%this.NZ_GetPath(%this.target) == -1)
						return; //Forcibly stop the loop, cuz -1 means the zombie despawned.
				}else{
					%this.updateTick--;
				}
				
				//Check the count once more just in case.
				if(%this.pathCount){
					
					//Okay we still have a count, safe to check for node :)
					%node=%this.path[%this.pathCount-1];
					if(NZ_Distance(%pos,%node.getPosition()) <= 1){
						//%this.path.remove(%node); //Remove it from list.
						%this.pathCount--; //Decrease the count.
						if(%this.pathCount){
							//Only move position if count is still valid.
							%this.setMoveDestination(vectorAdd(%pos,vectorScale(vectorSubtract(%this.path[%this.pathCount-1].getPosition(),%pos),2.5)));
						}
					}
				}
				
			}else{
				
				if(%this.NZ_GetPath(%this.target) == -1)
					return; //Forcibly stop the loop, cuz -1 means the zombie despawned.
				
			}
			
		}
		%this.schedule(500,"NZ_MainLoop");
	}
}

function AIPlayer::NZ_ResetHellHound(%this){
	
	%this.setMaxForwardSpeed(PlayerHellHound.maxForwardSpeed);
	%this.setMaxSideSpeed(PlayerHellHound.maxSideSpeed);
	%this.setMaxBackwardSpeed(PlayerHellHound.maxBackwardSpeed);
	%this.setMaxCrouchForwardSpeed(PlayerHellHound.maxForwardCrouchSpeed);
	%this.setMaxCrouchSideSpeed(PlayerHellHound.maxSideCrouchSpeed);
	%this.setMaxCrouchBackwardSpeed(PlayerHellHound.maxBackwardCrouchSpeed);
	
}

function AIPlayer::NZ_NoiseMaking(%this){
	
	if(!isObject(%this) || %this.getState() $= "Dead"){
		return; //End this function if zombie is dead.
	}
	
	%playAttack=false;
	if(isObject(%this.target))
		if(NZ_Distance(%this.getHackPosition(),%this.target.getHackPosition()) <= 9)
			%playAttack=true;
	
	if(%this.isHellHound){
		if(%playAttack){
			%sound="NZ_HHAtk" @ getRandom(6);
		}else{
			if(NZ_Distance(%this.getHackPosition(),%this.target.getHackPosition()) <= 36){
				%sound="NZ_HHClose" @ getRandom(3);
			}else{
				%sound="NZ_HHAmb" @ getRandom(11);
			}
		}
	}else{
		%sound="NZ_ZombieAmb" @ getRandom(5);
		if(%playAttack){
			%sound="NZ_ZombieAtk" @ getRandom(15);
		}
	}
	
	if(%playAttack || (!%playAttack && !getRandom(5))){
		serverPlay3D(%sound,%this.getHackPosition());
		if(%playAttack){
			%pos=%this.target.getEyePoint();
			if(%this.target.isCrouched()){
				%pos=%this.target.getPosition();
			}
			%this.setAimLocation(%pos);
			
			if(%this.isHellHound){
				%this.setMaxForwardSpeed(0);
				%this.setMaxSideSpeed(0);
				%this.setMaxBackwardSpeed(0);
				%this.setMaxCrouchForwardSpeed(0);
				%this.setMaxCrouchSideSpeed(0);
				%this.setMaxCrouchBackwardSpeed(0);
				
				%this.schedule(1500,"NZ_ResetHellHound");
				%this.schedule(1500,"clearAim");
			}else{
				%this.schedule(1000,"clearAim");
			}
			%this.playThread(2,"activate2");
			%this.setImageTrigger(0,1);
			%this.setImageTrigger(0,0);
		}
	}
	
	%this.schedule(1000,"NZ_NoiseMaking");
}


//Support functions

function AIPlayer::NZ_CreateCrawler(%this){
	%this.setCrouching(1); //Forever crouching.
	//Randomize their crouching state.
	%state=getRandom(2);
	if(%state == 0){
		if(getRandom(1)){
			%this.hideNode(rshoe);
			%this.setNodeColor(lshoe,"1 0 0 1");
		}else{
			%this.hideNode(lshoe);
			%this.setNodeColor(rshoe,"1 0 0 1");
		}
	}else if(%state == 1){
		%this.hideNode(rshoe);
		%this.hideNode(lshoe);
		%this.setNodeColor(pants,"1 0 0 1");
	}else{
		//All his lower limbs are fucking gone.
		%this.hideNode(rshoe);
		%this.hideNode(lshoe);
		%this.hideNode(pants);
		if(%mini.Round >= 7){
			%this.setMaxForwardSpeed(%this.getMaxForwardSpeed()*0.5);
			%this.setMaxSideSpeed(%this.getMaxSideSpeed()*0.5);
			%this.setMaxBackwardSpeed(%this.getMaxBackwardSpeed()*0.5);
			%this.setMaxCrouchForwardSpeed(%this.getMaxCrouchForwardSpeed()*0.5);
			%this.setMaxCrouchSideSpeed(%this.getMaxCrouchSideSpeed()*0.5);
			%this.setMaxCrouchBackwardSpeed(%this.getMaxCrouchBackwardSpeed()*0.5);
		}
	}
}

function AIPlayer::NZ_GetClosestTarget(%this){
	
	%closest=false;
	%min=999999999;
	
	%pos=%this.getPosition();
	%mini=%this.minigame;
	
	//If there is any monkeys and they are not hell hounds, priortize targeting them.
	if(%count = %mini.NZ_MonkeyBombs.getCount() && !%this.isHellHound){
		for(%i=0;%i<%count;%i++){
			%monkey=%mini.NZ_MonkeyBombs.getObject(%i);
			%dist=NZ_Distance(%pos,%monkey.getPosition());
			if(%dist < %min && %dist <= 4096){ //4096 is 64 squared or 128 studs range.
				%min=%dist;
				%closest=%monkey;
			}
		}
	}
	
	//No monkeys, okay we can target players.
	if(!%closest){
		for(%i=0;%i<%mini.numMembers;%i++){
			%cl=%mini.member[%i];
			if(isObject(%player=%cl.player) && %player.getState() !$= "Dead" && !%cl.Downed){
				%distance=NZ_Distance(%pos,%player.getPosition());
				if(%distance < %min){
					%closest=%player;
					%min=%distance;
				}
			}
		}
	}
	
	%this.target=%closest;
	
}

function NZ_GetNearestNode(%pos){

	%closest=false;
	//Im unsure whether 4x4 will pick up nodes that are like 3 studs away.
	//So im doing an extra unit incase, so gap is like 4 studs, yet the minimal connection is 3.
	//So this is basically definitely going to fucking return a node.
	//Unless you are a fucking troll and spawn zombies in a room with no nodes...
	//Or just fucking retarded.
	//Im going to fire a raycast from it position and downward.
	//That way no matter the elevation, they wont fucking lag everything.
	//And I can do a smaller search, im doing 30 downward which is 50 studs height. or 150 plates.
	//%raycast=containerRaycast(vectorAdd(%pos,"0 0 0.1"),vectorAdd(%pos,"0 0 -30"),$TypeMasks::TerrainObjectType | $TypeMasks::fxBrickObjectType);
	//if(%raycast){
		//If it get something, update the position to the raycast position.
	//	%pos=PosFromRaycast(%raycast);
	//}
	
	//This is like raycast, but without the exploit of standing on an edge and glitching nodes out.
	initContainerBoxSearch(%pos,"1.25 1.25 1.2",$TypeMasks::fxBrickObjectType);
	while(!containerSearchNext() && getWord(%pos,2) >= 0.6){
		%pos=vectorAdd(%pos,"0 0 -0.6");
		initContainerBoxSearch(%pos,"1.25 1.25 1.2",$TypeMasks::fxBrickObjectType);
	}
	
	%min=999999999;
	initContainerBoxSearch(%pos,"5 5 1.2",$TypeMasks::fxBrickAlwaysObjectType);
	while(isObject(%brick=containerSearchNext())){
		
		if(!isObject(%brick.group))
			continue;
		
		%distance=NZ_Distance(%pos,%brick.getPosition());
		if(%distance < %min){
			%closest=%brick;
			%min=%distance;
		}
		
	}
	
	
	return %closest;
}

//Why create this when you can use vectorDist?
//1. the vectordist uses sqrt function which is time consuming expensive.
//2. the distance for the most part doesn't really matter. cuz we can just square the range or something.
//3. so because of this, the distance formula is the most optimized possible by reducing cycles and addressing.
function NZ_Distance(%posA,%posB){
	%x=firstWord(%posB)-firstWord(%posA);
	%y=getWord(%posB,1)-getWord(%posA,1);
	%z=getWord(%posB,2)-getWord(%posA,2);
	return %x*%x+%y*%y+%z*%z;
}

//Apparently blockland doesnt have vectorSubtract which is fucking stupid.
//So I am creating it here instead, it will help bot navigation alot.
function vectorSubtract(%posB,%posA){
	return firstWord(%posB)-firstWord(%posA) SPC getWord(%posB,1)-getWord(%posA,1) SPC getWord(%posB,2)-getWord(%posA,2);
}


//We are having global simsets for pathfinding. since really it is one at a time.
$NZ_Open=new SimSet();
$NZ_Close=new SimSet();
//$NZ_Reverse=new SimSet();


//The mighty and holy A* algorithm! MUHAHAHAHA

//Also to the blocklander named: aebaadcode, with BLID of: 224485, hope you are fucking happy now
//that I release this, so please for the love of god, stop pestering me for this shit.
//Next time if you want something, do it yourself, I don't care if it is re-inventing the wheel.
//Cuz I have to do that anyways for this pathfinding since A* been done many times anyways.

function GetPathToRoom(%mini,%startGroup,%endGroup){
	
	//See if the chunk is cached, if so check if it is enabled, if yes then return check,
	//Otherwise just return false. If neither of them just attempt to calculate.
	if(%cachedChunk = $NZ_CachedPath[%mini,%startGroup,%endGroup]){
		if(%cachedChunk.isEnabled)
			return %cachedChunk;
		else
			return false;
	}
	
	while($NZ_Open.getCount())
		$NZ_Open.remove($NZ_Open.getObject(0));

	while($NZ_Close.getCount())
		$NZ_Close.remove($NZ_Close.getObject(0));

	//while($NZ_Reverse.getCount()){
	//	$NZ_Reverse.remove($NZ_Reverse.getObject(0));
	//}
	
	%startPos=%startGroup.position;
	%endPos=%endGroup.position;
	for(%g=0;%g<%mini.NZ_TotalGroups;%g++){
		%group=%mini.NZ_NodeGroups.getObject(%g);
		if(!%group.isEnabled)
			continue;
		%group.F=%group.G=999999999;
		//%group.H=%distance;
		%group.P="";
	}
	
	%startGroup.G=0;
	%startGroup.F=%startGroup.NZ_DistanceTo[%endGroup];
	$NZ_Open.add(%startGroup);
	
	%closeCount=0;
	%openCount=1;
	while(%openCount){
		
		%current=false;
		for(%i=0;%i<%openCount;%i++){
			%group=$NZ_Open.getObject(%i);
			if(!%current || %group.F < %current.F){
				%current=%group;
			}
		}
		
		if(%current==%endGroup){
			break;
		}
		
		$NZ_Open.remove(%current);
		%openCount--;
		$NZ_Close.add(%current);
		%closeCount++;
		
		%currPos=%current.position;
		for(%i=0;%i<%current.groupCount;%i++){
			%neighbour=%current.groupNeighbours[%i];
			
			if(!%neighbour.isEnabled){
				continue;
			}
			
			%inClose=false;
			for(%k=0;%k<%closeCount;%k++){
				if(%neighbour==$NZ_Close.getObject(%k)){
					%inClose=true;
					break;
				}
			}
			if(%inClose){
				continue;
			}
			
			%currentG=%current.G + %current.NZ_DistanceTo[%neighbour];
			
			%inOpen=false;
			for(%k=0;%k<%openCount;%k++){
				if(%neighbour==$NZ_Open.getObject(%k)){
					%inOpen=true;
					break;
				}
			}
			if(!%inOpen){
				$NZ_Open.add(%neighbour);
				%openCount++;
			}else if(%currentG >= %neighbour.G){
				continue;
			}
			
			%neighbour.P=%current;
			%neighbour.G=%currentG;
			%neighbour.F=%currentG + %neighbour.NZ_DistanceTo[%endGroup];
			
		}
		
	}
	
	%count=0;
	while(isObject(%endGroup.P)){
		%reverse[%count] = %endGroup;
		%endGroup=%endGroup.P;
		%count++;
	}
	
	if(%count){
		$NZ_CachedPath[%mini,%startGroup,%reverse[0]] = %reverse[%count-1]; //Store the cache.
		return %reverse[%count-1];
	}
	
	return false; //It failed to do so.
	
}

function AIPlayer::NZ_GetPath(%this,%target){
	
	if(!isObject(%this) || %this.getState() $= "Dead" || !isObject(%this.target) || %this.target.client.Downed || %this.target.getState() $= "Dead")
		return 0;
	
	%mini=%this.minigame;
	//%target=%this.target;
	
	//First, get the node closest to the zombitch.
	%start=NZ_GetNearestNode(%this.getPosition());
	
	//First, get the node closest to the zombitch's target.
	%end=NZ_GetNearestNode(%target.getPosition());
	
	//If one or both aren't object, dont bother.
	//This will prevent a server killing lag...
	if(!isObject(%start) || !isObject(%end))
		return 0;
	
	%startPos=%start.getPosition();
	
	%startGroup=%start.group;
	%endGroup=%end.group;
	
	if(%startGroup != %endGroup){
		if(%group=GetPathToRoom(%mini,%startGroup,%endGroup)){
			//There is a chunk to explore, get closest end node then.
			%end=false;
			%min=999999999;
			for(%i=0;%i<%group.count;%i++){
				%node=%group.nodes[%i];
				%distance=NZ_Distance(%startPos,%node.getPosition());
				if(%distance < %min){
					%end=%node;
					%min=%distance;
				}
			}
		}else{
			//Okay they are in the impossible chunk paths, let despawn them and respawn to hope for the best.
			//First increase the zombiecount.
			%mini.ZombieCount++;
			// then delete the zombie object along with their path simset.
			//if(isObject(%this.path))
			//	%this.path.delete();
			%this.delete();
			return -1; //Stop right here.
		}
	}
	
	//Check once more, cuz the end might of updated due to room to room.
	if(!isObject(%end))
		return 0;
	
	%this.pathCount=0;
	//while(%this.pathCount){
	//	%this.path.remove(%this.path.getObject(0));
	//	%this.pathCount--;
	//}
	
	//Let check if they cached the path before.
	if($NZ_CachedPath[%mini,%start,%end]){
		//Yes they did.
		%this.pathCount=$NZ_CachedPath[%mini,%start,%end]; //start and end just stores how many nodes.
		for(%i=0;%i<%this.pathCount;%i++)
			%this.path[%i]=$NZ_CachedPath[%mini,%start,%end,%i]; //It just the index version stores the node.
		%nodePos=%this.path[%this.pathCount-1].getPosition();
		%this.setMoveDestination(vectorAdd(%nodePos,vectorScale(vectorSubtract(%nodePos,%this.getPosition()),2.5)));
		return 1; //Of course we got a path? It is cached man!
	}
	
	while($NZ_Open.getCount())
		$NZ_Open.remove($NZ_Open.getObject(0));
		
	while($NZ_Close.getCount())
		$NZ_Close.remove($NZ_Close.getObject(0));
		
	//while($NZ_Reverse.getCount())
	//	$NZ_Reverse.remove($NZ_Reverse.getObject(0));
	
	%endPos=%end.getPosition();
	
	//Reset everything I guess?
	for(%i=0;%i<%startGroup.count;%i++){
		%node=%startGroup.nodes[%i];
		%node.F=%node.G=999999999;
		//%node.H=%distance;
		%node.P="";
	}
	
	//The H (heuristic) value is the distance between a node and the target.
	//The G value is the distance between a node and the start.
	//The F is the total of G+H
	//The P is the parent of the node. (How to get back)
	
	%start.G=0;
	%start.F=%start.NZ_DistanceTo[%end];
	
	$NZ_Open.add(%start);
	
	%closeCount=0;
	%openCount=1;
	while(%openCount){
		
		%current=false;
		for(%i=0;%i<%openCount;%i++){
			%node=$NZ_Open.getObject(%i);
			if(!%current || %node.F < %current.F){
				%current=%node;
			}
		}
		
		if(%current==%end){
			break;
		}
		
		$NZ_Open.remove(%current);
		%openCount--;
		$NZ_Close.add(%current);
		%closeCount++;
		
		%currPos=%current.getPosition();
		for(%i=0;%i<%current.neighboursCount;%i++){
			%neighbour=%current.neighbours[%i];
			
			if(!%neighbour.group.isEnabled){
				continue;
			}
			
			%inClose=false;
			for(%k=0;%k<%closeCount;%k++){
				if(%neighbour==$NZ_Close.getObject(%k)){
					%inClose=true;
					break;
				}
			}
			if(%inClose){
				continue;
			}
			
			%currentG=%current.G + %current.NZ_DistanceTo[%neighbour];
			
			%inOpen=false;
			for(%k=0;%k<%openCount;%k++){
				if(%neighbour==$NZ_Open.getObject(%k)){
					%inOpen=true;
					break;
				}
			}
			if(!%inOpen){
				$NZ_Open.add(%neighbour);
				%openCount++;
			}else if(%currentG >= %neighbour.G){
				continue;
			}
			
			%neighbour.P=%current;
			%neighbour.G=%currentG;
			%neighbour.F=%currentG + %neighbour.NZ_DistanceTo[%end];
			
		}
		
	}
	
	//Okay, what is the result?
	while(isObject(%end.P)){
		%this.path[%this.pathCount] = %end;
		%this.pathCount++;
		%end=%end.P;
	}
		
		
	//for(%i=%count-1;%i>-1;%i--){
	//	%this.path.add(%reverse[%i]);
	//	%this.pathCount++;
	//}
	
	if(%this.pathCount){
		
		$NZ_CachedPath[%mini,%start,%this.path[0]]=%this.pathCount; //Store the path cache.
		for(%i=0;%i<%this.pathCount;%i++)
			$NZ_CachedPath[%mini,%start,%this.path[0],%i]=%this.path[%i];
		
		//Set move destination
		%nodePos=%this.path[%this.pathCount-1].getPosition();
		%this.setMoveDestination(vectorAdd(%nodePos,vectorScale(vectorSubtract(%nodePos,%this.getPosition()),2.5)));
		return 1;
	}
	
	return 0;
	
}
