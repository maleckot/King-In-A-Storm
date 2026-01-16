using SQLite4Unity3d;

public class PlayerWeapons {
    [PrimaryKey, AutoIncrement]
    public int Id {
        get; set;
    }
    public int PlayerId {
        get; set;
    }  // Player's ID (foreign key reference)

    public string equippedWeapon {
        get; set;
    }

    public string Axe {
        get; set;
    }

    public string Boomerang {
        get; set;
    }

    public string Whip {
        get; set;
    }

    public string Sword {
        get; set;
    }

    public bool AxeUnlocked {
        get; set;
    }  // Axe is unlocked by default
    public bool BoomerangUnlocked {
        get; set;
    }  // Boomerang starts locked
    public bool WhipUnlocked {
        get; set;
    }  // Whip starts locked
    public bool SwordUnlocked {
        get; set;
    }  // Sword starts locked

    // locked and unlocked states for each weapons
}
