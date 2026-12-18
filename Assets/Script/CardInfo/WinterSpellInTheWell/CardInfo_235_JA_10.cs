using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_235_JA_10 : CardInfo
{
    public CardInfo_235_JA_10()
    {
        this.cardNo = "235_JA_10";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "ジュディ・ホップス";
        this.cardName2 = "特捜班のボス";
        this.power = 6;
        this.toughness = 4;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.SlawomirManiak;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Detective };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift4 };
        this.expansion = EnumController.Expansion.WinterSpellInTheWell;
        this.title = EnumController.Title.Zootopia;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "変身４（４(インク)を支払うことであなたの《ジュディ・ホップス》の上にこのカードをプレイしてもよい。）\r\n 【多角的視点】あなたのターンの間、あなたの探偵・キャラクターは警戒と耐久 +２を得る。（警戒を持つキャラクターは回避を持つかのようにチャレンジできる。耐久 +２を持つキャラクターに与えられるダメージは２減る。）";
    }
}
