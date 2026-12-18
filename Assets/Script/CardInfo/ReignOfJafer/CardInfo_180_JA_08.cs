using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_180_JA_08 : CardInfo
{
    public CardInfo_180_JA_08()
    {
        this.cardNo = "180_JA_08";
        this.inkCost = 2;
        this.availableInk = true;
        this.cardName1 = "アトランティスのクリスタル";
        this.cardName2 = "";
        this.power = -1;
        this.toughness = -1;
        this.lore = -1;
        this.illustrator = EnumController.Illustrator.Greez;
        this.classList = new List<EnumController.Class>();
        this.color = new List<EnumController.Colors> { EnumController.Colors.Sapphire };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ReignOfJafar;
        this.title = EnumController.Title.AtlantisTheLostEmpire;
        this.type = EnumController.Type.Item;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【光のシールド】(エグザード)，２(インク)：キャラクター１体を選び、そのキャラクターはあなたの次のターンの始めまで、耐久+２と支援を得る。（耐久+２を持つキャラクターに与えられるダメージは２減る。支援を持つキャラクターがクエストするたび、他のキャラクター１体を選び、このターン、それの(攻撃力)を選んだキャラクターの(攻撃力)に加えてもよい。）";
    }
}
