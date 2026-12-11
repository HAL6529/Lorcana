using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_044_JA_08 : CardInfo
{
    public CardInfo_044_JA_08()
    {
        this.cardNo = "044_JA_08";
        this.inkCost = 2;
        this.availableInk = false;
        this.cardName1 = "甥っ子たちの貯金箱";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.JeremyAdams;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Amber };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.DuckTales;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Uncommon;
        this.cardText = "【身内の犯行】あなたの場に《ドナルドダック》という名前のキャラクターがいるなら、このアイテムをプレイするコストの支払いは１(インク)減る。\r\n 【口止め料】(エグザード)：キャラクター１体を選び、あなたの次のターンの始めまで、-１(攻撃力)する。";
    }
}
