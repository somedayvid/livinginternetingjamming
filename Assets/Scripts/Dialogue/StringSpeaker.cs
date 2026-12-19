using UnityEngine;
using System.Collections.Generic;

/// <summary>
/// Holds a speaker enum and the speaker's line
/// </summary>
public class StringSpeaker
{
    private Speaker speakerChar;
    private string line;

    public Speaker SpeakerChar
    {
        get { return speakerChar; } 
    }

    public string Line
    {
        get { return line; }
    }

    public StringSpeaker()
    {
        line = string.Empty;
        speakerChar = Speaker.DEFAULT;
    }

    public StringSpeaker(Speaker speakerChar, string line)
    {
        this.line = line;
        this.speakerChar = speakerChar;
    }
}
