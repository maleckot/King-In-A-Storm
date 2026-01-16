using SQLite4Unity3d;

public class PlayerStats {
    [PrimaryKey, AutoIncrement]
    public int Id {
        get; set;
    }
    public int PlayerId {
        get; set;
    }  // Player's ID (foreign key reference)

    public int Health {
        get; set;
    }
    public int HealthRegen {
        get; set;
    }
    public float MovementSpeed {
        get; set;
    }
    public int Damage {
        get; set;
    }
    public int Armor {
        get; set;
    }
    public float MagnetRadius {
        get; set;
    }

    // Player's stat upgrade levels (1-5)
    public int HealthLevel {
        get; set;
    }
    public int HealthRegenLevel {
        get; set;
    }
    public int MovementSpeedLevel {
        get; set;
    }
    public int DamageLevel {
        get; set;
    }
    public int ArmorLevel {
        get; set;
    }
    public int MagnetRadiusLevel {
        get; set;
    }
}
