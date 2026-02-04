using Godot;
using System;
using System.Collections.Generic;

public struct SpeedChange{
    public float speed;
    public int charIndex;

    public SpeedChange(){
        speed = 0.0f;
        charIndex = 0;
    }
};

public struct Typesound{
    public int type;
    public string path;
    public List<AudioStream> sounds;
    public Dictionary<string,int> charMap;
    public float volume;
    public float pitchVariation;

    public Typesound(){
        type = 0;
        path = null;
        sounds = new List<AudioStream>();
        charMap = new Dictionary<string,int>();
        volume = 0;
        pitchVariation = 0;
    }
};

public struct Font{
    public string path;
    public FontFile file;
    public int size;

    public Font(){
        path = null;
        file = null;
        size = -1;
    }
};

public struct Page{
    public string text;
    public Vector2 position;
    public List<SpeedChange> speeds;
    public Typesound typesound;
    public Font font;
    public Sprite2D portrait;
    public float alpha;
    public bool canSkip;

    public Page(){
        text = "";
        position = new Vector2();
        speeds = new List<SpeedChange>();
        speeds.Add(new SpeedChange());
        typesound = new Typesound();
        font = new Font();
        alpha = 1.0f;
        canSkip = true;
    }
};

public partial class TextDisplay : Node2D
{
    [Export] public RichTextLabel text;
    [Export] public TextEdit textEdit;
    [Export] public SpinBox indexSelector;
    [Export] public SpinBox lengthSelector;
    [Export] public SpinBox positionXSelector;
    [Export] public SpinBox positionYSelector;
    [Export] public Button typeButton;
    
    [Export] public SpinBox speedSelector;
    [Export] public SpinBox speedIndexSelector;
    [Export] public SpinBox speedCharacterSelector;

    [Export] public SpinBox portraitPosXSelector;
    [Export] public SpinBox portraitPosYSelector;
    [Export] public SpinBox portraitRectXSelector;
    [Export] public SpinBox portraitRectYSelector;
    [Export] public SpinBox portraitRectWSelector;
    [Export] public SpinBox portraitRectHSelector;
    [Export] public SpinBox portraitScaleSelector;
    [Export] public Button portraitFileButton;
    
    [Export] public Button sfxFileButton;
    [Export] public Button sfxClearButton;
    [Export] public SpinBox sfxVolumeSelector;
    [Export] public SpinBox sfxPitchSelector;

    [Export] public Button fontFileButton;
    [Export] public SpinBox fontSizeSelector;
    [Export] public Button fontClearButton;

    [Export] public Button saveButton;

    private AudioHandler audioHandler;
    
    private int index = 0;
    private int length = 1;
    private List<Page> pages = new List<Page>();
    private Vector2 defaultPosition;

    private float revealTimer = 0.0f;
    private List<SpeedChange> revealSpeeds = new List<SpeedChange>();
    private int speedIndex = 0;
    
    private Sprite2D portrait = new Sprite2D();

    private Typesound typesound = new Typesound();

    private Font font = new Font();
    private int fontSize = 0;
    
    private FileDialog CreateDialog(FileDialog.FileModeEnum mode = FileDialog.FileModeEnum.OpenFile){
        FileDialog dialog = new FileDialog();
        dialog.Access = FileDialog.AccessEnum.Filesystem;
        dialog.FileMode = mode;
        dialog.UseNativeDialog = true;
        dialog.Visible = true;
        return dialog;
    }

    private void FlipPage(int value){
        portrait.Visible = false;

        Page page = pages[index];
        page.text = text.Text;
        page.speeds = revealSpeeds;
        page.typesound = typesound;
        page.font = font;
        page.portrait = portrait;
        pages[index] = page;
        
        index = value;
        
        if(index >= pages.Count){
            pages.Add(new Page());
            text.Text = textEdit.Text = "";
            typesound = new Typesound();
            font = new Font();
            CreatePortrait();
            revealSpeeds = new List<SpeedChange>();
            revealSpeeds.Add(new SpeedChange());
            speedIndex = 0;
            
            positionXSelector.Value = positionYSelector.Value = 0.0f;

            speedSelector.Value = 0.0f;
            speedCharacterSelector.Value = speedIndexSelector.Value = 0;

            portraitPosXSelector.Value = portraitPosYSelector.Value = 0;
            portraitRectXSelector.Value = portraitRectYSelector.Value = 0;
            portraitRectWSelector.Value = portraitRectHSelector.Value = 32;
            portraitScaleSelector.Value = 1.0f;

            fontSizeSelector.Value = text.GetThemeDefaultFontSize();

            sfxVolumeSelector.Value = sfxPitchSelector.Value = 0.0f;
        }else{
            textEdit.Text = pages[index].text;
            revealSpeeds = pages[index].speeds;
            typesound = pages[index].typesound;
            font = pages[index].font;
            portrait = pages[index].portrait;
            portrait.Visible = true;
            
            speedIndex = 0;
            speedSelector.Value = revealSpeeds[0].speed;
            speedCharacterSelector.Value = revealSpeeds[0].charIndex;
            speedIndexSelector.Value = 0;

            portraitPosXSelector.Value = portrait.Position.X - defaultPosition.X;
            portraitPosYSelector.Value = portrait.Position.Y - defaultPosition.Y;
            portraitRectXSelector.Value = portrait.RegionRect.Position.X;
            portraitRectYSelector.Value = portrait.RegionRect.Position.Y;
            portraitRectWSelector.Value = portrait.RegionRect.Size.X;
            portraitRectHSelector.Value = portrait.RegionRect.Size.Y;
            portraitScaleSelector.Value = portrait.Scale.X;

            fontSizeSelector.Value = font.size;

            sfxVolumeSelector.Value = typesound.volume;
            sfxPitchSelector.Value = typesound.pitchVariation;
        }
    }

    private AudioStream LoadAudio(string path){
        switch(path.GetExtension()){
            case "mp3":
                return AudioStreamMP3.LoadFromFile(path);
            case "ogg":
                return AudioStreamOggVorbis.LoadFromFile(path);
            case "wav":
                return AudioStreamWav.LoadFromFile(path);
        }

        return null;
    }

    private void CreatePortrait(){
        portrait = new Sprite2D();
        portrait.RegionEnabled = true;
        portrait.RegionRect = new Rect2(0,0,32,32);
        portrait.Centered = false;
        portrait.Position = defaultPosition;
        AddChild(portrait);
    }

    public override void _Ready(){
        GD.Randomize();
        
        audioHandler = GetNode<AudioHandler>("/root/ROOT2D/AUDIOHANDLER");
        
        defaultPosition = text.Position;
        
        positionXSelector.ValueChanged += (value) => {text.Position = new Vector2(defaultPosition.X + (float)value, text.Position.Y);};
        positionYSelector.ValueChanged += (value) => {text.Position = new Vector2(text.Position.X, defaultPosition.Y + (float)value);};

        indexSelector.ValueChanged += (value) => FlipPage((int)value);
        
        lengthSelector.ValueChanged += (value) => {
            length = (int)value;
            indexSelector.MaxValue = length - 1;
        };
        
        speedSelector.ValueChanged += (value) => {
            SpeedChange temp = revealSpeeds[speedIndex];
            temp.speed = (float)value;
            revealSpeeds[speedIndex] = temp;
        };
        
        speedIndexSelector.ValueChanged += (value) => {
            speedIndex = (int)value;
            if(speedIndex >= revealSpeeds.Count)
                revealSpeeds.Add(new SpeedChange());
            
            speedSelector.Value = revealSpeeds[speedIndex].speed;
            speedCharacterSelector.Value = revealSpeeds[speedIndex].charIndex;
        };
        
        speedCharacterSelector.ValueChanged += (value) => {
            if(speedIndex != 0){
                SpeedChange temp = revealSpeeds[speedIndex];
                temp.charIndex = (int)value;
                revealSpeeds[speedIndex] = temp;
            }else{
                speedCharacterSelector.Value = 0;
            }
        };

        typeButton.Pressed += () => {
            text.VisibleCharacters = 0;
            revealTimer = 0.0f;
            speedIndex = 0;
        };

        portraitFileButton.Pressed += () => {
            FileDialog dialog = CreateDialog();

            dialog.FileSelected += (path) => {
                Image img = new Image();
                img.Load(path);
                portrait.Texture = ImageTexture.CreateFromImage(img);
            };
        };

        portraitPosXSelector.ValueChanged += (value) => {portrait.Position = new Vector2(defaultPosition.X + (float)value, portrait.Position.Y);};
        portraitPosYSelector.ValueChanged += (value) => {portrait.Position = new Vector2(portrait.Position.X, defaultPosition.Y + (float)value);};
        
        portraitRectXSelector.ValueChanged += (value) => {portrait.RegionRect = new Rect2((int)value, portrait.RegionRect.Position.Y, portrait.RegionRect.Size);};
        portraitRectYSelector.ValueChanged += (value) => {portrait.RegionRect = new Rect2(portrait.RegionRect.Position.X, (int)value, portrait.RegionRect.Size);};
        portraitRectWSelector.ValueChanged += (value) => {portrait.RegionRect = new Rect2(portrait.RegionRect.Position, (int)value, portrait.RegionRect.Size.Y);};
        portraitRectHSelector.ValueChanged += (value) => {portrait.RegionRect = new Rect2(portrait.RegionRect.Position, portrait.RegionRect.Size.X, (int)value);};

        portraitScaleSelector.ValueChanged += (value) => {portrait.Scale = new Vector2((float)value, (float)value);};

        fontFileButton.Pressed += () => {
            FileDialog dialog = CreateDialog();

            dialog.FileSelected += (path) => {
                // Godot doesn't like to load fonts from outside res:// through normal means,
                // so we have to treat it like a binary file. This problem shouldn't exist
                // outside the editor since we'll be storing neccessary files in res://.
                Godot.FileAccess file = Godot.FileAccess.Open(path, Godot.FileAccess.ModeFlags.Read);
                FontFile fontFile = new FontFile();
                fontFile.Data = file.GetBuffer((long)file.GetLength());
                text.AddThemeFontOverride("normal_font", fontFile);

                font = new Font();
                font.path = path;
                font.file = fontFile;
                font.size = text.GetThemeDefaultFontSize();

                /*
                Page page = pages[index];
                page.fontPath = path;
                pages[index] = page;
                */
            };
        };

        fontSizeSelector.ValueChanged += (value) => {
            text.AddThemeFontSizeOverride("normal_font_size", (int)value);
            font.size = (int)value;
            
            /*
            Page page = pages[index];
            page.fontSize = (int)value;
            pages[index] = page;
            */
        };

        fontClearButton.Pressed += () => {font = new Font();};

        sfxClearButton.Pressed += () => {
            typesound = new Typesound();
            
            /*
            streams[index] = new Typesound();

            Page page = pages[index];
            page.audioPath = null;
            pages[index] = page;
            */
        };

        sfxFileButton.Pressed += () => {
            FileDialog dialog = CreateDialog(FileDialog.FileModeEnum.OpenAny);

            dialog.FileSelected += (path) => {
                typesound = new Typesound();
                typesound.type = 1;

                if(path.GetExtension() == ""){
                    DirAccess folder = DirAccess.Open(path);
                    folder.ListDirBegin();
                    
                    string file = folder.GetNext();
                    while(file != "") typesound.sounds.Add(LoadAudio(path + file));
                    typesound.type = 2;
                }else if(path.GetExtension() == "json"){
                    FileAccess file = FileAccess.Open(path, FileAccess.ModeFlags.Read);
                    Json json = new Json();
                    json.Parse(file.GetAsText());
                    Godot.Collections.Dictionary<string,string> tempCharMap = json.Data.As<Godot.Collections.Dictionary<string,string>>();

                    string folder = path.GetBaseDir();
                    foreach(string key in tempCharMap.Keys){
                        typesound.sounds.Add(LoadAudio(folder + "/" + tempCharMap[key]));
                        typesound.charMap[key] = typesound.sounds.Count - 1;

                        GD.Print(key + " / " + typesound.charMap[key]);
                    }

                    typesound.type = 3;
                }else{
                    typesound.sounds.Add(LoadAudio(path));
                }
            };
        };

        sfxClearButton.Pressed += () => {
            typesound = new Typesound();
            
            /*
            streams[index] = new Typesound();
            
            Page page = pages[index];
            page.audioType = 0;
            page.audioPath = null;
            pages[index] = page;
            */
        };

        sfxPitchSelector.ValueChanged += (value) => {
            typesound.pitchVariation = (float)value;
            
            /*
            pitchVariation = (float)value;

            Page page = pages[index];
            page.pitchVariation = (float)value;
            pages[index] = page;
            */
        };

        saveButton.Pressed += () => {
            FileDialog dialog = CreateDialog(FileDialog.FileModeEnum.SaveFile);

            dialog.FileSelected += (path) => {
                string completePath = (path.GetExtension().Contains("json")) ? path : path + ".json";
                FileAccess save = FileAccess.Open(completePath, FileAccess.ModeFlags.Write);

                List<string> printText = new List<string>();
                List<Vector2> printPosition = new List<Vector2>();
                List<List<float>> printSpeed = new List<List<float>>();
                List<List<int>> printCharIndex = new List<List<int>>();                
                List<string> printPortraitPath = new List<string>();
                List<Vector2> printPortraitPosition = new List<Vector2>();
                List<Rect2> printPortraitRect = new List<Rect2>();
                List<int> printAudioType = new List<int>();
                List<string> printAudioPath = new List<string>();
                List<float> printPitchVariation = new List<float>();
                List<float> printVolume = new List<float>();
                List<string> printFontPath = new List<string>();
                List<int> printFontSize = new List<int>();
                List<float> printAlpha = new List<float>();
                List<bool> printCanSkip = new List<bool>();

                int len = 0;
                foreach(Page page in pages){
                    printText.Add(page.text);
                    printPosition.Add(page.position);
                    
                    List<float> toAddSpeeds = new List<float>();
                    List<int> toAddIndex = new List<int>();
                    for(int i = 0; i < page.speeds.Count; i++){
                        toAddSpeeds.Add(page.speeds[i].speed);
                        toAddIndex.Add(page.speeds[i].charIndex);
                    }
                    printSpeed.Add(toAddSpeeds);
                    printCharIndex.Add(toAddIndex);

                    printPortraitPath.Add(page.portrait.Texture.ResourcePath);
                    printPortraitPosition.Add(page.portrait.Position);
                    printPortraitRect.Add(page.portrait.RegionRect);
                    printAudioPath.Add(page.typesound.path);
                    printAudioType.Add(page.typesound.type);
                    printPitchVariation.Add(page.typesound.pitchVariation);
                    printVolume.Add(page.typesound.volume);
                    printFontPath.Add(page.font.path);
                    printFontSize.Add(page.font.size);
                    printAlpha.Add(page.alpha);
                    printCanSkip.Add(page.canSkip);

                    len++;
                }

                string toPrint = "[";
                for(int i = 0; i < len; i++){
                    toPrint += "{ \"sentence\": \"" + printText[i] + "\",";
                    toPrint += "\"position\": {\"x\": " + printPosition[i].X.ToString() + ", \"y\": " + printPosition[i].Y.ToString() + "},";
                    
                    toPrint += "\"revealSpeeds\": {";
                    for(int j = 0; j < printSpeed[i].Count; j++){
                        toPrint += "\"" + printCharIndex[i][j].ToString() + "\": " + printSpeed[i][j].ToString("0.000");
                        if(j < printSpeed[i].Count-1) toPrint += ",";
                    }
                    toPrint += "},";

                    toPrint += "\"alpha\": " + printAlpha[i].ToString("0.00") + ",";
                    toPrint += "\"canSkip\": " + (printCanSkip[i] ? "true," : "false,");
                    
                    if(printFontPath[i] == ""){
                        toPrint += "\"font\": null,";
                    }else{
                        toPrint += "\"font\": {\"path\": \"" + printFontPath[i] +
                            "\", \"size\": " + printFontSize[i].ToString() + "},";
                    }

                    if(printPortraitPath[i] == ""){
                        toPrint += "\"portrait\": null,";
                    }else{
                        toPrint += "\"portrait\": {\"path\": \"" + printPortraitPath[i] +
                            "\", \"positition\": {\"x\": " + printPortraitPosition[i].X.ToString() + ", \"y\": " + printPortraitPosition[i].Y.ToString() + 
                            "}, \"rect\": {\"x\": " + printPortraitRect[i].Position.X.ToString() + ", \"y\": " + printPortraitRect[i].Position.Y.ToString() +
                            ", \"w\": " + printPortraitRect[i].Size.X + ", \"h\": " + printPortraitRect[i].Size.Y +
                            "}},";
                    }
                    
                    if(printAudioType[i] != 0){
                        toPrint += "\"sfx\": {\"type\": ";
                        switch(printAudioType[i]){
                            case 1:
                                toPrint += "\"flat\",";
                                break;
                            case 2:
                                toPrint += "\"set\",";
                                break;
                            case 3:
                                toPrint += "\"animalese\",";
                                break;
                        }
                        toPrint += "\"path\": \"" + printAudioPath[i] + "\",";
                        toPrint += "\"volume\": " + printVolume[i].ToString("0.00") + ",";
                        toPrint += "\"pitchVariation\": " + printPitchVariation[i].ToString("0.000") + "}";
                    }else{
                        toPrint += "\"sfx\": null";
                    }

                    toPrint += "}";
                    if(i < len-1) toPrint += ",";
                }
                toPrint += "]";

                GD.Print(toPrint);
                save.StoreString(toPrint);
            };
        };

        fontSizeSelector.Value = text.GetThemeDefaultFontSize();

        pages.Add(new Page());
        revealSpeeds.Add(new SpeedChange());
        typesound = new Typesound();

        CreatePortrait();
    }

    
    public override void _Process(double delta){
        text.Text = textEdit.Text;
        speedCharacterSelector.MaxValue = text.Text.Length;
        
        revealTimer += (float)delta;
        if(revealTimer >= revealSpeeds[speedIndex].speed && text.VisibleRatio < 1.0f){
            revealTimer = 0.0f;
            if(revealSpeeds[speedIndex].speed != 0.0f){
                text.VisibleCharacters++;
            }else{
                do{
                    text.VisibleCharacters++;
                }while(text.VisibleRatio < 1.0f && !(speedIndex+1 < revealSpeeds.Count && text.VisibleCharacters == revealSpeeds[speedIndex+1].charIndex));
            }

            if(speedIndex+1 < revealSpeeds.Count && text.VisibleCharacters == revealSpeeds[speedIndex+1].charIndex)
                speedIndex++;
            
            if(typesound.type != 0){
                switch(typesound.type){
                    case 1:
                        audioHandler.PushSFX(typesound.sounds[(int)(GD.Randi() % typesound.sounds.Count)]);
                        break;
                    case 2:
                        if(typesound.charMap.ContainsKey(text.Text[text.VisibleCharacters - 1].ToString()))
                            audioHandler.PushSFX(typesound.sounds[typesound.charMap[text.Text[text.VisibleCharacters - 1].ToString()]]);
                        else if(text.Text[text.VisibleCharacters - 1] != ' ')
                            audioHandler.PushSFX(typesound.sounds[typesound.charMap["default"]]);
                        break;
                }
                if(typesound.pitchVariation > 0.0f)
                    ((AudioEffectPitchShift)AudioServer.GetBusEffect(AudioServer.GetBusIndex("TSFX"), 0)).PitchScale = ((GD.Randf() % typesound.pitchVariation/2) - typesound.pitchVariation/2) + 1.0f;
                else
                    ((AudioEffectPitchShift)AudioServer.GetBusEffect(AudioServer.GetBusIndex("TSFX"), 0)).PitchScale = 1.0f;
            }
        }
    }

}
