using Godot;
using System.Collections.Generic;
using System.Dynamic;

public class PlayerData {

    public bool newFile = true;
    public string saveFileVersion = GameMaster.gameVersion;
    public int checkpoint = 0;
    public int overworldCheckpoint = 0;
    public Vector3 PlayerPosition = new Vector3();
    public Vector3 PlayerRotation = new Vector3();
    public Vector3 CameraRotation = new Vector3();
    public eSceneNames savedScene = eSceneNames.Game;

    public Dictionary<string, string> sampleDictionary = new Dictionary<string, string>() {
        { "zero", "0" },
        { "one", "1" },
        { "two", "2" },
        { "test", "original test" },
    };

}