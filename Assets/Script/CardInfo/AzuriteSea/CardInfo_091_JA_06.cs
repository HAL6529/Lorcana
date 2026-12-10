using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_091_JA_06 : CardInfo
{
    public CardInfo_091_JA_06()
    {
        this.cardNo = "091_JA_06";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "バジル";
        this.cardName2 = "探偵二十面相";
        this.power = 4;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.StefanoSpagnuolo;
        this.classList = new List<EnumController.Class>() { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Detective };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Emerald };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift4 };
        this.expansion = EnumController.Expansion.AzuriteSea;
        this.title = EnumController.Title.TheGreatMouseDetective;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "変身４（４(インク)を支払うことであなたの《バジル》の上にこのカードをプレイしてもよい。）\r\n 【実に摩訶不思議だ】あなたのターンの間、あなたのインクウェルにカード１枚が置かれるたび、「１(インク)を支払うことで対戦相手１人を選び、そのプレイヤーはカードを１枚選んで捨てる。」をしてもよい。";
    }
}
