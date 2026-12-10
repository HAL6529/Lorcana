using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CardInfo_138_JA_07 : CardInfo
{
    public CardInfo_138_JA_07()
    {
        this.cardNo = "138_JA_07";
        this.inkCost = 4;
        this.availableInk = true;
        this.cardName1 = "モーリス";
        this.cardName2 = "型破りな発明家";
        this.power = 5;
        this.toughness = 2;
        this.lore = 1;
        this.illustrator = EnumController.Illustrator.AndyEstradaAndGregShrader;
        this.classList = new List<EnumController.Class> { EnumController.Class.StoryBorn, EnumController.Class.Mentor, EnumController.Class.Inventor };
        this.color = new List<EnumController.Colors> { EnumController.Colors.Ruby };
        this.keywordAvility = new List<EnumController.KeywordAvility>();
        this.expansion = EnumController.Expansion.ArchaziasIsland;
        this.title = EnumController.Title.BeautyAndTheBeast;
        this.type = EnumController.Type.Character;
        this.rare = EnumController.Rare.Rare;
        this.cardText = "【ど～なっとる！？】このキャラクターをプレイしたとき、あなたのアイテム１つを選び、退場させることでカードを１枚引いてもよい。《モーリスの自動マキ割り機》という名前のアイテムが退場したなら、２(攻撃力)以下のキャラクター１体を選び、退場させてもよい。";
    }
}
