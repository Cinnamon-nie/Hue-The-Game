using UnityEngine;

public static class EconomyManager
{
    private const string PRISM_KEY = "Player_Prism";
    private const string UNDO_KEY = "Booster_Undo";
    private const string STEPS_KEY = "Booster_Steps";

    public static void initDefaultIfNeeded()
    {
        if (!PlayerPrefs.HasKey(PRISM_KEY))
        {
            PlayerPrefs.SetInt(PRISM_KEY, 50);
            PlayerPrefs.SetInt(UNDO_KEY, 0);
            PlayerPrefs.SetInt(STEPS_KEY, 0);
            PlayerPrefs.Save();
        }
    }

    public static int getPrism() => PlayerPrefs.GetInt(PRISM_KEY, 0);

    public static void addPrism(int amount)
    {
        PlayerPrefs.SetInt(PRISM_KEY, getPrism() + amount);
        PlayerPrefs.Save();
    }

    public static bool spendPrism(int amount)
    {
        int current = getPrism();
        if(current < amount) return false;
        PlayerPrefs.SetInt(PRISM_KEY, current - amount);
        PlayerPrefs.Save();
        return true;
    }

    public static int getUndoCount() => PlayerPrefs.GetInt(UNDO_KEY, 0);

    public static void addUndo(int amount)
    {
        PlayerPrefs.SetInt(UNDO_KEY, getUndoCount() + amount);
        PlayerPrefs.Save();
    }

    public static bool useUndo()
    {
        int current = getUndoCount();
        if(current <= 0) return false;
        PlayerPrefs.SetInt(UNDO_KEY, current - 1);
        PlayerPrefs.Save();
        return true;
    }

    public static int getStepsBoosterCount() => PlayerPrefs.GetInt(STEPS_KEY, 0);

    public static void addStepsBooster(int amount)
    {
        PlayerPrefs.SetInt(STEPS_KEY, getStepsBoosterCount() + amount);
        PlayerPrefs.Save();
    }

    public static bool useStepsBooster()
    {
        int current = getStepsBoosterCount();
        if(current <= 0) return false;
        PlayerPrefs.SetInt(STEPS_KEY, current - 1);
        PlayerPrefs.Save();
        return true;
    }

    public static void resetData()
    {
        PlayerPrefs.DeleteKey(PRISM_KEY);
        PlayerPrefs.DeleteKey(UNDO_KEY);
        PlayerPrefs.DeleteKey(STEPS_KEY);
        PlayerPrefs.DeleteKey("Booster_Undo_Unlocked");
        PlayerPrefs.DeleteKey("Booster_Step_Unlocked");
        initDefaultIfNeeded();
    }
}
