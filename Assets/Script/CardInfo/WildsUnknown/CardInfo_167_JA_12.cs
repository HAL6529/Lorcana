using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_167_JA_12 : CardInfo
{
    public CardInfo_167_JA_12()
    {
        this.cardNo = "167_JA_12";
        this.inkCost = 3;
        this.availableInk = true;
        this.cardName1 = "レンジャー・プレーン";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.EmilyAbeydeera;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.WildsUnknown;
        this.title = EnumController.Title.Chipmunk;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【航空支援】あなたのキャラクターは支援を得る。（支援を持つキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、それの(攻撃力)を選んだキャラクターの(攻撃力)に加えてもよい。）\r\n 【急上昇】(エグザード)：１０(攻撃力)以上のキャラクター１体を選び、このターン、+３(ロア値)する。";
    }
}
