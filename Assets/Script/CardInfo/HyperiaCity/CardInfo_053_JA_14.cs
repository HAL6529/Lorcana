using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_053_JA_14 : CardInfo
{
    public CardInfo_053_JA_14()
    {
        this.cardNo = "053_JA_14";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "ゴライアス";
        this.cardName2 = "動き出した戦士";
        this.power = 5;
        this.toughness = 5;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.RafalWojtunik;
        this.classList = new List<EnumController.Class>() { EnumController.Class.DreamBorn, EnumController.Class.Hero, EnumController.Class.Gargoyle };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amethyst };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.Gargoyles;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【夜来たる時】あなたの各ターンに一度、カードを１枚選んで捨ててもよい。そうしたなら、このキャラクターからダメージを２つまで、選んだ対戦相手のキャラクター１体に移動する。\r\n 【昼は石像】あなたの手札が３枚以上あるなら、このキャラクターはレディしない。";
    }
}
