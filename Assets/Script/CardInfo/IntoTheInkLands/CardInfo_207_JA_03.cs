using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_207_JA_03 : CardInfo
{
    public CardInfo_207_JA_03()
    {
        this.cardNo = "207_JA_03";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "プライドランド";
        this.cardName2 = "プライドロック";
        this.power = 2;
        this.toughness = 7;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.BeverlyArceAndJonathanLivslyst;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.IntoTheInkLands;
        this.title = EnumController.Title.TheLionKing;
        this.type = EnumController.Type.Location;
        this.rare = EnumController.Rare.Enchanted;
        this.cardText = "【命あるものはつながっているんだ】ここにいるキャラクターは+２(意志力)される。\r\n 【ライオンの王国】ここにあなたのプリンス/ 王様・キャラクターがいるなら、あなたがキャラクターをプレイするコストの支払いは１(インク)減る。";
    }
}
