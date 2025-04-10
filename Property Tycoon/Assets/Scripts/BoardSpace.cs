using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public enum PropertyType { Standard, Utility, Station };
public class BoardSpace : MonoBehaviour
{
    //Data file structure
    public int position;
    public string propName;
    public string propGroup; //colour / type
    public string action; //e.g take 200
    public bool canBeBought;

    public int cost;
    public bool variableRent;

    public int[] rentLevels; //[0] = no houses etc

    public Player Owner; //null if unowned
    public int houseCount; //0-4 or 5 for hotel

   public PropertyType type = PropertyType.Standard;



}
