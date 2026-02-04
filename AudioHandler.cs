using Godot;
using Godot.Collections;
using System;

[GlobalClass]
public partial class AudioHandler : Node
{
    [Export] public Array<AudioStreamPlayer> sfxPlayers = new Array<AudioStreamPlayer>();
    
    private Array<AudioStream> sfxQueue = new Array<AudioStream>();

    public void PushSFX(AudioStream sfx){
        if(!AttemptSFXPush(sfx)) sfxQueue.Add(sfx);
    }

    private bool AttemptSFXPush(AudioStream sfx){
        foreach(AudioStreamPlayer player in sfxPlayers){
            if(!player.Playing){
                player.Stream = sfx;
                player.Play();
                GD.Print("Pushed SFX " + sfx);
                return true;
            }
        }

        GD.Print("No available players.");
        return false;
    }

    public override void _PhysicsProcess(double delta){
        if(sfxQueue.Count > 0){
            bool found = true;
            do{
                found = AttemptSFXPush(sfxQueue[0]);
                if(found) sfxQueue.RemoveAt(0);
            }while(found && sfxQueue.Count > 0);
        }
    }
}
