using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_032_JA_04 : CardInfo
{
    public CardInfo_032_JA_04()
    {
        this.cardNo = "032_JA_04";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "レコードプレーヤー";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.SimoneBuonfantino;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.UrsulasReturn;
        this.title = EnumController.Title.LiloAndStitch;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Common;
        this.cardText = "【これ見て！】あなたが歌をプレイするたび、キャラクター１体を選び、あなたの次のターンの始めまで、-２(攻撃力)する。\r\n 【ヒットパレード】あなたの《スティッチ》という名前のキャラクターは、歌を歌う際にコストが +１されているものとして扱う。";
    }
}
