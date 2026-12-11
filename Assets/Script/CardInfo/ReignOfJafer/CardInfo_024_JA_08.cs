using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_024_JA_08 : CardInfo
{
    public CardInfo_024_JA_08()
    {
        this.cardNo = "024_JA_08";
        this.inkCost = 7;
        this.availableInk = false;
        this.cardName1 = "レック・イット・ラルフ";
        this.cardName2 = "あばれん坊くん";
        this.power = 7;
        this.toughness = 5;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.JaviSalas;
        this.classList = new List<EnumController.Class> { EnumController.Class.FloodBorn, EnumController.Class.Hero, EnumController.Class.Racer };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber, EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift5 };
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.WreckItRalph;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.SuperRare;
        this.cardText = "変身５（５(インク)を支払うことであなたの《レック・イット・ラルフ》の上にこのカードをプレイしてもよい。）\r\n 【もう一回走ろうぜ！】このキャラクターをプレイしたとき、またはこれがクエストするたび、あなたの捨て札からコスト６以下のレーサー・キャラクター・カード１枚を手札に戻してもよい。そうしたなら、ロアを１つ得る。";
    }
}
