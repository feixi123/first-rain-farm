using UnityEngine;
using System;
using System.IO;
namespace FirstRain {
    public partial class WorldGame {
        private void NewGame()
        {
            State = new WorldState();
            State.rng=Environment.TickCount;
            State.seeds[0] = 3; State.seeds[1] = 2; State.seeds[2] = 1;
            State.unlocked[0] = State.unlocked[1] = State.unlocked[2] = true;
            for (int i = 0; i < State.plots.Length; i++) State.plots[i] = new WorldPlot();
            for (int i = 0; i < State.pets.Length; i++) State.pets[i] = new WorldPet();
            for (int y = 7; y <= 9; y++) for (int x = 8; x <= 10; x++) State.plots[y * FarmW + x].tilled = true;
            for(int y=7;y<=9;y++) for(int x=8;x<=9;x++) {
                var plot=State.plots[y*FarmW+x];
                plot.crop=(x+y)%3;
                plot.growth=WorldCatalog.GrowDays[plot.crop]-(y==8?1:0);
                plot.water=1;
            }
            State.visitReady[1]=true;
            GenerateCave(); State.forecast = Roll(100) < 35 ? 1 : 0; Save();
        }

        private void GenerateCave()
        {
            for (int y = 0; y < WildH; y++) for (int x = 0; x < WildW; x++)
            {
                int index = y * WildW + x;
                bool room = (x >= 1 && x <= 7 && y >= 8 && y <= 14) || (x >= 12 && x <= 17 && y >= 8 && y <= 13);
                State.caveTiles[index] = room ? 1 : (Roll(100) < 12 ? 2 : 0);
            }
            for (int x = 7; x <= 12; x++) State.caveTiles[11 * WildW + x] = 1;
        }

        public void Save()
        {
            if (State == null || string.IsNullOrEmpty(savePath)) return;
            try
            {
                if (PlayerTransform != null) { State.playerX = PlayerTransform.position.x; State.playerY = PlayerTransform.position.y; }
                Directory.CreateDirectory(Application.persistentDataPath);
                if(State.mineLevels!=null && State.mineLevels.Length==3*Cells)
                    Array.Copy(State.caveTiles,0,State.mineLevels,(State.caveFloor-1)*Cells,Cells);
                string temp=savePath+".tmp";
                File.WriteAllText(temp,JsonUtility.ToJson(State,true));
                if(File.Exists(savePath)) File.Replace(temp,savePath,savePath+".bak"); else File.Move(temp,savePath);
            }
            catch (Exception e) { Debug.LogWarning("保存世界失败：" + e.Message); }
        }

        private void Load()
        {
            if (!File.Exists(savePath)) { if(ImportLegacy()) Save(); else NewGame(); return; }
            try
            {
                State = JsonUtility.FromJson<WorldState>(File.ReadAllText(savePath));
                if (State == null || State.plots == null || State.plots.Length != FarmW * FarmH || State.caveTiles == null || State.caveTiles.Length != WildW * WildH) throw new Exception("存档不完整");
                for (int i = 0; i < State.plots.Length; i++) if (State.plots[i] == null) State.plots[i] = new WorldPlot();
                if (State.pets == null || State.pets.Length != 4) State.pets = new WorldPet[4];
                for (int i = 0; i < 4; i++) if (State.pets[i] == null) State.pets[i] = new WorldPet();
                if (State.visitReady == null || State.visitReady.Length != 3) State.visitReady = new bool[3];
                if (State.visitWait == null || State.visitWait.Length != 3) State.visitWait = new int[3];
                if (State.qualityCounts == null || State.qualityCounts.Length != 8) State.qualityCounts = new int[8];
                if (State.traitCounts == null || State.traitCounts.Length != 40) State.traitCounts = new int[40];
            }
            catch (Exception e) {
                Debug.LogWarning("读取世界失败：" + e.Message);
                File.Copy(savePath,savePath+".corrupt",true);
                if(File.Exists(savePath+".bak")){
                    try{
                        var backup=JsonUtility.FromJson<WorldState>(File.ReadAllText(savePath+".bak"));
                        if(backup!=null && backup.plots.Length==FarmW*FarmH && backup.caveTiles.Length==Cells){
                            State=backup; Notice="已恢复最近的存档备份。";return;
                        }
                    }catch(Exception ex){Debug.LogWarning(ex.Message);}
                }
                NewGame();
            }
        }
    }
}
