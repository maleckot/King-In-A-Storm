using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using SQLite4Unity3d;

[System.Serializable]

public class PlayerTable {
    [PrimaryKey, AutoIncrement]
    public int PlayerId {
        get; set;
    }
    public string PlayerName {
        get; set;
    }

    public int PlayerGem {
        get; set;
    }

    public int PlayerGold {
        get; set;
    }

    public int Map2Unlocked {
        get; set;
    }

    public int Map3Unlocked {
        get; set;
    }

    public int Map4Unlocked {
        get; set;
    }
}
