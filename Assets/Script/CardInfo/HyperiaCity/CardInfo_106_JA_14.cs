using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_106_JA_14 : CardInfo
{
    public CardInfo_106_JA_14()
    {
        this.cardNo = "106_JA_14";
        this.inkCost = 6;
        this.availableInk = true;
        this.cardName1 = "ヘクター・リヴェラ";
        this.cardName2 = "世界に届いた歌";
        this.power = 5;
        this.toughness = 5;
        this.lore = 2;
        this.illustrator = EnumController.Illustrator.CristianRomero;
        this.classList = new List<EnumController.Class> { EnumController.Class.DreamBorn, EnumController.Class.Mentor };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility> { EnumController.KeywordAvility.Shift4 };
        this.expansion = EnumController.Expansion.HyperiaCity;
        this.title = EnumController.Title.Coco;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Legendary;
        this.cardText = "変身４（４(インク)を支払うことであなたの《ヘクター・リヴェラ》の上にこのカードをプレイしてもよい。）\r\n 【大ヒット曲】このキャラクターがクエストするたび、またはこれが各ターンで初めて歌を歌うたび、あなたのデッキの上からカードを３枚見る。歌・カードを１枚公開し手札に加えてもよい。残りを捨て札に置く。";
    }
}
