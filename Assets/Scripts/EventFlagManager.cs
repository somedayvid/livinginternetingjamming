using System;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;
using System.Collections;

public enum EventFlag
{
    NONE,
    OPEN_CURTAINS,
    TO_COMPUTER,
    TO_HUB,
    TO_ROOM_FROM_RECEPTION,
    TO_BATHROOM_FROM_RECEPTION,
    TO_RECEPTION_FROM_BATHROOM,
    TO_RECEPTION_FROM_CAT,
    TO_CAT_FROM_RECEPTION,
    TO_BOSS_FROM_HORSE,
    TO_HORSE_FROM_BOSS,
    TO_HORSE_FROM_CAT,
    TO_CAT_FROM_HORSE,
    KNOCK_KNOCK,
    PLAY_ARTICLE,
    PLAY_PEEL,
    PLAY_SORT,
    LOST_AT_GAME,
    UNLOCK_CAT_ROOM,
    RECEPTIONIST,
    TO_ROBOT_RECEPTION,
    INTERACTED_RIGHT_STALL,
    CREEPYAHH_THING,
    MOUSE_SQUEAK,
    TO_ROBOT_HALL,
    TO_ROBOT_RECEPTIONIST_FROM_HALL,
    TO_HALL_FROM_ROBOT_RECEPTIONIST,
    TO_APPLE_FROM_ROBOT_RECEPTIONIST,
    TO_ROBOT_RECEPTIONIST_FROM_APPLE,
    TO_COLLAPSE_FROM_APPLE,
    TO_APPLE_FROM_COLLAPSE,
    TO_FINALE_FROM_COLLAPSE,
    TO_COLLAPSE_FROM_FINALE,
    TO_FINAL_CUTSCENE,
    INTERACT_FAT_CAT,
    INTERACT_DISPENSER,
    BUFF_FLEX,
    GAME_END,
    DRINK_WATER,
}
public enum RealFlags
{
    NONE,
    OPENED_CURTAINS,
    CAT_ROOM_UNLOCKED,
    TALKED_TO_RECEPTIONIST,
    WARNED_BY_CREEPY_CAT,
    DONT_SPAWN_CREEPY_CAT,
    DISPENSER_INTERACTED,
    INTERACTED_FAT_CAT,
    JUST_TRUE,
    ENTERED_RECEPTION,
    BEAT_SORTING,
    BEAT_APPLE,
    BEAT_ARTICLE,
    APPLE_DOOR_UNLOCKED,
    FINAL_ROOM_UNLOCKED,
    GO_OUTSIDE,
}

//NGL I DONT THINK I AM USING FLAGS CORRECTLY AT ALL
public class EventFlagManager : MonoBehaviour
{
    public static EventFlagManager instance;
    public static EventFlagManager Get()
    {
        return instance;
    }

    private EventFlag current = EventFlag.NONE;
    private EventFlag currentDialogueComplete = EventFlag.NONE;

    public Dictionary<RealFlags, bool> parameterFlags;

    public EventFlag doorDirectionEntered = EventFlag.NONE;

    private int timesInteractedWithCreep = 0;

    private void OnEnable()
    {
        EventBus.on_EventTriggered += AssignCurrentFlag;
        EventBus.on_PlayerReachedDestination += ProcessEvent;
        EventBus.on_DialogueFinished += ProcessDialogueCompleteEvents;
    }

    void Awake()
    {
        instance = this;
        parameterFlags = new Dictionary<RealFlags, bool>();

        foreach(RealFlags rf in Enum.GetValues(typeof(RealFlags)))
        {
            parameterFlags.Add(rf, false);
        }
        parameterFlags[RealFlags.JUST_TRUE] = true;

        //TEST CODE
        //parameterFlags[RealFlags.OPENED_CURTAINS] = true;
        //parameterFlags[RealFlags.CAT_ROOM_UNLOCKED] = true;
    }

    private void AssignCurrentFlag(EventFlag flag)
    {
        current = flag;
        currentDialogueComplete = flag;
    }

    private void ProcessDialogueCompleteEvents()
    {
        switch (currentDialogueComplete)
        {
            case EventFlag.BUFF_FLEX:
                AudioManager.Get().PlayAudioBit("BuffFlex");

                EventBus.do_SpeakerAction("Flex", SpeakerDictionary.GetSpeaker(Speaker.BUFF_CAT).anim);

                StartCoroutine(ResetAnimation(SpeakerDictionary.GetSpeaker(Speaker.BUFF_CAT).anim, 1.0f));
                break;
            case EventFlag.PLAY_SORT:
                if (parameterFlags[RealFlags.BEAT_SORTING])
                {
                    EventBus.do_ReadySceneTransition(10, current);
                }
                else 
                {
                    EventBus.do_StartSortingGame();
                }
                break;
            case EventFlag.PLAY_ARTICLE:
                if (parameterFlags[RealFlags.BEAT_ARTICLE])
                {
                    parameterFlags[RealFlags.APPLE_DOOR_UNLOCKED] = true;
                }
                else
                {
                    EventBus.do_StartArticleGame();
                }
                break;
            case EventFlag.PLAY_PEEL:
                if (parameterFlags[RealFlags.BEAT_APPLE])
                {
                    parameterFlags[RealFlags.FINAL_ROOM_UNLOCKED] = true;
                }
                else
                {
                    EventBus.do_StartApplesGame();
                }
                break;
            case EventFlag.GAME_END:
                EventBus.do_PlayVideo("ending.mp4");
                parameterFlags[RealFlags.GO_OUTSIDE] = true;
                break;
            case EventFlag.DRINK_WATER:
                AudioManager.Get().PlayAudioBit("Drink");
                break;
            default:
                print("You kind of suck ngl");
            break;
        }
        currentDialogueComplete = EventFlag.NONE;
    }

    private void ProcessEvent()
    {
        switch (current)
        {
            default:
                print("yo dipshit, you didnt connect me to anything");
                break;
            case EventFlag.KNOCK_KNOCK:
                //i guess play audio omg i need to get the audio manager up fuckkkk
                AudioManager.Get().PlayAudioBit("Knock");
                break;
            case EventFlag.NONE:
                break;
            case EventFlag.TO_COMPUTER:
                if (parameterFlags[RealFlags.OPENED_CURTAINS])
                {
                    EventBus.do_ReadySceneTransition(1, current);
                    AudioManager.Get().PlayAudioBit("Computer");
                    AudioManager.Get().StopMusic(1.0f);
                }
                break;
            case EventFlag.TO_HUB:
                EventBus.do_ReadySceneTransition(1, current);
                break;
            case EventFlag.OPEN_CURTAINS:
                EventBus.do_PlayVideo("horror.mp4");
                parameterFlags[RealFlags.OPENED_CURTAINS] = true;
                break;
            case EventFlag.TO_ROOM_FROM_RECEPTION:
                EventBus.do_ReadySceneTransition(0, current);
                break;
            case EventFlag.TO_CAT_FROM_RECEPTION:
                if(parameterFlags[RealFlags.CAT_ROOM_UNLOCKED])
                {
                   EventBus.do_ReadySceneTransition(2, current); 
                   EnterDoor(EventFlag.TO_CAT_FROM_RECEPTION);
                }
                break;
            case EventFlag.TO_BATHROOM_FROM_RECEPTION:
                EventBus.do_ReadySceneTransition(3, current);
                EnterDoor(EventFlag.TO_BATHROOM_FROM_RECEPTION);
                break;
            case EventFlag.TO_RECEPTION_FROM_BATHROOM:
                EventBus.do_ReadySceneTransition(1, current);
                EnterDoor(EventFlag.TO_RECEPTION_FROM_BATHROOM);
                break;
            case EventFlag.TO_BOSS_FROM_HORSE:
                EventBus.do_ReadySceneTransition(5, current);
                EnterDoor(EventFlag.TO_BOSS_FROM_HORSE);
                break;
            case EventFlag.TO_HORSE_FROM_BOSS:
                EventBus.do_ReadySceneTransition(4, current);
                EnterDoor(EventFlag.TO_HORSE_FROM_BOSS);
                break;
            case EventFlag.TO_HORSE_FROM_CAT:
                EventBus.do_ReadySceneTransition(4, current);
                EnterDoor(EventFlag.TO_HORSE_FROM_CAT);
                break;
            case EventFlag.TO_CAT_FROM_HORSE:
                EventBus.do_ReadySceneTransition(2, current);
                EnterDoor(EventFlag.TO_CAT_FROM_HORSE);
                break;
            case EventFlag.TO_RECEPTION_FROM_CAT:
                EventBus.do_ReadySceneTransition(1, current);
                EnterDoor(EventFlag.TO_RECEPTION_FROM_CAT);
                break;
            case EventFlag.LOST_AT_GAME:
                EventBus.do_ReadySceneTransition(6, current);
                break;
            case EventFlag.UNLOCK_CAT_ROOM:
                parameterFlags[RealFlags.CAT_ROOM_UNLOCKED] = true;
                break;
            case EventFlag.RECEPTIONIST:
                parameterFlags[RealFlags.TALKED_TO_RECEPTIONIST] = true;
                parameterFlags[RealFlags.CAT_ROOM_UNLOCKED] = true;
                break;
            case EventFlag.TO_ROBOT_RECEPTION:
                EventBus.do_ReadySceneTransition(11, current);
                break;
            case EventFlag.INTERACTED_RIGHT_STALL:
                if (parameterFlags[RealFlags.WARNED_BY_CREEPY_CAT])
                {
                    parameterFlags[RealFlags.DONT_SPAWN_CREEPY_CAT] = true;
                    AudioManager.Get().StopMusic(20.0f);
                    EventBus.do_CreepyAhhThing();
                    AudioManager.Get().PlayAudioBit("Creep");
                }
                parameterFlags[RealFlags.WARNED_BY_CREEPY_CAT] = true;
                break;
            case EventFlag.INTERACT_FAT_CAT:
                parameterFlags[RealFlags.INTERACTED_FAT_CAT] = true;
                if (parameterFlags[RealFlags.DISPENSER_INTERACTED])
                {
                    AudioManager.Get().PlayAudioBit("FatYell");
                    
                    EventBus.do_SpeakerAction("Yell", SpeakerDictionary.GetSpeaker(Speaker.FAT_CAT).anim);

                    StartCoroutine(ResetAnimation(SpeakerDictionary.GetSpeaker(Speaker.FAT_CAT).anim, 2.0f));
                }
                break;
            case EventFlag.INTERACT_DISPENSER:
                if (parameterFlags[RealFlags.INTERACTED_FAT_CAT])
                {
                    parameterFlags[RealFlags.DISPENSER_INTERACTED] = true;
                    EventBus.do_Activate_Nibble();
                }
                break;
            case EventFlag.TO_APPLE_FROM_ROBOT_RECEPTIONIST:
                if (parameterFlags[RealFlags.APPLE_DOOR_UNLOCKED])
                {
                    EventBus.do_ReadySceneTransition(13, current);
                }
                break;
            case EventFlag.TO_COLLAPSE_FROM_APPLE:
                if (parameterFlags[RealFlags.FINAL_ROOM_UNLOCKED])
                {
                    EventBus.do_ReadySceneTransition(14, current);
                }
                break;
            case EventFlag.TO_FINALE_FROM_COLLAPSE:
                EventBus.do_ReadySceneTransition(12, current);
                break;
        }
        current = EventFlag.NONE;
    }

    private IEnumerator ResetAnimation(Animator anim, float time)
    {
        yield return new WaitForSeconds(time);
        EventBus.do_SpeakerAction("Idle", anim);
    }

    private void EnterDoor(EventFlag flag)
    {
        AudioManager.Get().StopMusic(0.5f);
        AudioManager.Get().PlayAudioBit("Door");
        doorDirectionEntered = flag;
    }

    public bool FlagCheck(RealFlags rf)
    {
        return parameterFlags[rf];
    }

    public void SetFlag(RealFlags rf)
    {
        parameterFlags[rf] = true;
    }

    private void OnDisable()
    {
        EventBus.on_EventTriggered -= AssignCurrentFlag;
        EventBus.on_PlayerReachedDestination -= ProcessEvent;
        EventBus.on_DialogueFinished -= ProcessDialogueCompleteEvents;
    }
}
