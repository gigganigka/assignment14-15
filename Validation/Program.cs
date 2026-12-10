using System;
class Program
{
    static int count;
    static void Check(bool ok,string name){if(!ok)throw new Exception(name);count++;Console.WriteLine("PASS "+name);}
    static void Main()
    {
        var ad=new ReleaseAdPolicy();Check(ad.CanInterstitial(0),"First break eligible");
        Check(ad.Begin(10),"Begin");Check(!ad.Begin(20),"No concurrent ads");Check(!ad.Finish(),"Early close gives no reward");
        Check(!ad.CanInterstitial(189.999),"Cooldown includes rewarded/fullscreen");Check(ad.CanInterstitial(190),"Cooldown boundary 180s");
        ad.Begin(190);ad.EarnReward();ad.EarnReward();Check(ad.Finish(),"Earned reward granted");Check(!ad.Finish(),"No double reward");
        ad.EarnReward();Check(!ad.Finish(),"Late callback ignored");ad.Begin(400);Check(!ad.Finish(),"Next ad resets earned state");
        var time=new HitStopState();time.Freeze(1,.05f);Check(time.Scale==0,"Hit stop freezes");time.Tick(1.051);Check(time.Scale==1,"Hit stop ends in realtime");
        time.SetManualPause(true);time.Freeze(10,.05f);time.Tick(100);Check(time.Scale==0,"Hit stop cannot undo pause");
        time.SetManualPause(false);time.SetSuspended(true);Check(time.Scale==0,"Suspension pauses");time.SetSuspended(false);Check(time.Scale==1,"Suspension released");
        var a=new LevelData{id=1};var b=new LevelData{id=2};var catalog=new GameCatalog{levels=new[]{a,b},items=new ItemStats{levelClearScore=10,scorePerSecond=2}};
        var save=new SaveData{unlocked=new[]{1},completed=Array.Empty<int>()};RunProgress.Prepare(save,1,1,0,3);save.rewardedReviveUsed=true;
        Check(RunProgress.Complete(save,catalog,a,1,5,3)==RunProgress.Completion.NextLevel,"Level transition");
        Check(save.currentHp==1&&save.levelEntryHp==1,"Remaining HP preserved");Check(!save.rewardedReviveUsed,"Next level resets revive eligibility");
        Check(save.runScore==20&&save.levelEntryScore==20,"Score/time bonus once");
        Check(RunProgress.Complete(save,catalog,b,0,0,3)==RunProgress.Completion.Invalid,"Dead cannot complete");
        RunProgress.Prepare(save,2,3,save.levelEntryScore,3);Check(save.currentHp==3&&!save.hasCheckpoint,"Explicit restart prepares full HP");
        Check(RunProgress.Complete(save,catalog,b,1,0,3)==RunProgress.Completion.Finished&&!save.runActive,"Final completion");
        ReleaseLanguage.Select("ru");Check(ReleaseLanguage.Translate("NEW RUN")=="НОВАЯ ИГРА","Russian menu");
        Check(ReleaseLanguage.Translate("HAZARDS  ON")=="ОПАСНОСТИ: ВКЛ","Whitespace-normalized settings");
        Check(ReleaseLanguage.Translate("MUSIC  MUTED")=="МУЗЫКА  ВЫКЛ","Nested audio status");
        Check(ReleaseLanguage.Translate("L1  147s  SCORE 0")=="УР. 1  147 с  ОЧКИ 0","Dynamic HUD chooses specific pattern");
        Check(ReleaseLanguage.Translate("L1  MINT MEADOW  [CLEAR]")=="УР. 1  МЯТНЫЙ ЛУГ  [ПРОЙДЕНО]","Level name/status translated");
        ReleaseLanguage.Select("kk");Check(ReleaseLanguage.Translate("SETTINGS")=="БАПТАУЛАР","Kazakh menu");
        Check(ReleaseLanguage.Translate("PATROLLER\nChase !")=="КҮЗЕТШІ\nҚуу !","Enemy debug label translated");
        ReleaseLanguage.Select("en");Check(ReleaseLanguage.Translate("NEW RUN")=="NEW RUN","English round trip");
        Console.WriteLine("RESULT: "+count+" checks passed. Pure C# and string logic only; Unity APIs are stubs.");
    }
}
