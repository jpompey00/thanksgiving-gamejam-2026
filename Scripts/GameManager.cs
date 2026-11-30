using Godot;
using System;
using System.Collections.Generic;
using System.Linq;


public class GameManager : Node
{
    Minion selectedMinion = null;
    List<Enemy> enemyList = new List<Enemy>();
    List<Minion> minionList = new List<Minion>();
    HBoxContainer enemyContainer;
    HBoxContainer minionContainer;

    Control enemy1;
    Control enemy2;
    Control enemy3;
    Control enemy4;
    Minion warrior;
    Minion rogue;
    Minion monk;

    Portal portal;
    Player player;

    Control mouseTrackedNode;

    bool isGamePaused = false;
    bool isUpgradePromptUp = false;
    bool isGameOver = false;
    CanvasLayer upgradeMenu;

    //a dead minion needs a second press within this time to be revived
    const ulong REVIVE_CONFIRM_MS = 1500;
    Minion reviveCandidate;
    ulong reviveFirstPress;
    Label revivePrompt;

    //static so it survives the scene reload on restart
    static bool hasSeenStartScreen = false;
    CanvasLayer startScreen;
    int startPage = 0;
    readonly string[] startPages = { "res://Assets/Title-1v2.png", "res://Assets/Title-2v2.png" };

    const double RESPAWN_HEAL_PERCENT = 0.2;
    //from this level on, enemies gain two modifiers per level
    const int DOUBLE_MODIFIER_LEVEL = 5;
    List<PackedScene> enemyScenes = new List<PackedScene>();
    //blank placeholders holding the position of dead enemies
    List<Control> emptySlots = new List<Control>();
    Random random = new Random();

    int level = 1;
    //enemy modifiers collected so far, applied to every spawned enemy
    List<Modifier> activeModifiers = new List<Modifier>();



    public override void _Ready()
    {
        enemyScenes.Add(GD.Load<PackedScene>("res://Scenes/EnemyScenes/Enemy.tscn"));
        enemyScenes.Add(GD.Load<PackedScene>("res://Scenes/EnemyScenes/AttackEnemy.tscn"));
        enemyScenes.Add(GD.Load<PackedScene>("res://Scenes/EnemyScenes/AttackSpeedEnemy.tscn"));
        enemyScenes.Add(GD.Load<PackedScene>("res://Scenes/EnemyScenes/DefenseEnemy.tscn"));

        Godot.Collections.Array enemyArr = GetNode("/root/Control/Field/EnemyRow").GetChildren();


        foreach (var enemy in enemyArr)
        {
            if (enemy is Enemy)
            {
                registerEnemy((Enemy)enemy);
            }
        }

        Godot.Collections.Array MinionArr = GetNode("/root/Control/Field/MinionRow").GetChildren();
        foreach (var minion in MinionArr)
        {
            if (minion is Minion)
            {
                Minion m = (Minion)minion;
                minionList.Add(m);
                m.Connect("emitAttackSignal", this, nameof(attackFromMinionRecieved));
                if(minion is Warrior)
                {
                    warrior = m;
                }
                else if (minion is Monk)
                {
                    monk = m;
                }
                else if (minion is Rouge)
                {
                    rogue = m;
                }
            }
        }


        Godot.Collections.Array portalRowArr = GetNode("/root/Control/Field/PortalRow").GetChildren();
        foreach (var portalControl in portalRowArr)
        {
            if (portalControl is Portal)
            {
                Portal p = (Portal)portalControl;
                p.Connect("emitRespawnSignal", this, nameof(respawnPortalSignalRecieved));
                p.Connect("emitPortalDeathSignal", this, nameof(portalDeathSignalRecieved));

                portal = p;
            }
        }

        
        Godot.Collections.Array playerRowArr = GetNode("/root/Control/Field/PlayerRow").GetChildren();
        foreach (var playerControl in playerRowArr)
        {
            if (playerControl is Player)
            {
                Player p = (Player)playerControl;
                p.Connect("gameOverSignal", this, nameof(gameOverSignalRecieved));
                // p.Connect("emitPortalDeathSignal", this, nameof(portalDeathSignalRecieved));

                player = p;
            }
        }

        selectMinion(warrior);
        updateLevelCounter();

        if (!hasSeenStartScreen)
        {
            showStartScreen();
        }
    }



    public override void _Process(float delta)
    {
        if (reviveCandidate != null && OS.GetTicksMsec() - reviveFirstPress > REVIVE_CONFIRM_MS)
        {
            clearRevivePrompt();
        }
        inputManager();
    }

    public override void _UnhandledInput(InputEvent @event)
    {

    }


    //input function
    public void inputManager()
    {
        if (startScreen != null)
        {
            //only space is read on the start screen, Pause is bound to space
            if (Input.IsActionJustPressed("Pause"))
            {
                advanceStartScreen();
            }
            return;
        }

        if (isGameOver)
        {
            //only restart is allowed after game over, Pause is bound to space
            if (Input.IsActionJustPressed("Pause"))
            {
                GetTree().Paused = false;
                GetTree().ReloadCurrentScene();
            }
            return;
        }

        if (isUpgradePromptUp)
        {
            //gameplay input is ignored while choosing an upgrade
            return;
        }

        if (Input.IsActionJustPressed("Select_Warrior"))
        {
            /*
           Should decide what unit you're controlling
           Should revive the unit if it dies and put rez on cooldown
           I - none, O- none, flip flag
           */
            if (warrior != null && warrior is Minion)
            {
                if (warrior.isDead)
                {
                    tryRevive(warrior);
                } else
                {
                    selectMinion(warrior);
                // GD.Print("Warrior Selected = " + warrior.Name);
                }
            }
            else
            {
                // GD.Print("Issue selecting Warrior");
            }

        }
        else if (Input.IsActionJustPressed("Select_Rouge"))
        {
            if (rogue != null && rogue is Minion)
            {
                if (rogue.isDead)
                {
                    tryRevive(rogue);
                }
                else
                {
                    selectMinion(rogue);
                    // GD.Print("Rogue Selected = " + rogue.Name);
                }
            }
            else
            {
                // GD.Print("Issue selecting Rogue");
            }
        }
        else if (Input.IsActionJustPressed("Select_Monk"))
        {
            if (monk != null && monk is Minion)
            {
                if (monk.isDead)
                {
                    tryRevive(monk);
                }
                else
                {
                    selectMinion(monk);
                    // GD.Print("Monk Selected = " + monk.Name);
                }
            }
            else
            {
                // GD.Print("Issue selecting Monk");
            }
        }
        else if (Input.IsActionJustPressed("Ability_1"))
        {
            /*
            Based on the selected unit, and the hovered enemy
            it should queue up A1
            */
            // GD.Print("Ability 1 Pressed");
            if (selectedMinion != null)
            {
                selectedMinion.setAction(NextAction.ABILITY_1);
                if (mouseTrackedNode != null && mouseTrackedNode is Enemy)
                {
                    selectedMinion.target = (Enemy)mouseTrackedNode;
                }
                if (selectedMinion.target is Portal)
                {
                    selectedMinion.setAction(NextAction.AUTO);
                }
            }

        }
        else if (Input.IsActionJustPressed("Ability_2"))
        {
            // GD.Print("Ability 2 Pressed");
            if (selectedMinion != null)
            {
                selectedMinion.setAction(NextAction.ABILITY_2);
                if (mouseTrackedNode != null && mouseTrackedNode is Enemy)
                {
                    selectedMinion.target = (Enemy)mouseTrackedNode;
                }
                if (selectedMinion.target is Portal)
                {
                    selectedMinion.setAction(NextAction.AUTO);
                }
            }
        }
        else if (Input.IsActionJustPressed("Single_Target"))
        {
            /*
            Based on the selected enemy, and selected unit, it should
            direct aggro toward that one
            */
            // GD.Print("Single Target Pressed");
            if (selectedMinion != null)
            {
                selectedMinion.setAction(NextAction.AUTO);
                if (mouseTrackedNode != null && mouseTrackedNode is Enemy)
                {
                    selectedMinion.target = (Enemy)mouseTrackedNode;
                }
            }
        }
        else if (Input.IsActionJustPressed("Group_Target"))
        {
            /*
            Based on the selected enemy, it should
            direct all aggro toward that one
            */
            // GD.Print("Group Target Pressed");
            if (mouseTrackedNode != null && mouseTrackedNode is Enemy)
            {
                Enemy enemy = (Enemy)mouseTrackedNode;
                minionList.Where(m => !m.isDead).ToList().ForEach(m =>
                {
                    m.setAction(NextAction.AUTO);
                    m.target = enemy;
                });
            }
        }
        else if (Input.IsActionJustPressed("Pause"))
        {
            /*
            Should pause the game and all timers
            Should not be functional during upgrade time
            */
            // GD.Print("Pause Pressed");
            if (!isGamePaused && !isUpgradePromptUp)
            {
                GetTree().Paused = true;
                isGamePaused = true;
                // GD.Print("Paused");
            }
            else if (isGamePaused && !isUpgradePromptUp)
            {
                GetTree().Paused = false;
                isGamePaused = false;
                // GD.Print("Unpaused");
            }
        }
    }





    //the first press shows a prompt, a second press on the same minion revives it
    private void tryRevive(Minion minion)
    {
        if (!player.canRevive)
        {
            clearRevivePrompt();
            return;
        }

        if (reviveCandidate == minion && OS.GetTicksMsec() - reviveFirstPress <= REVIVE_CONFIRM_MS)
        {
            clearRevivePrompt();
            minion.revive();
            player.startReviveTimer();
            return;
        }

        clearRevivePrompt();
        reviveCandidate = minion;
        reviveFirstPress = OS.GetTicksMsec();
        showRevivePrompt(minion);
    }

    private void showRevivePrompt(Minion minion)
    {
        revivePrompt = new Label();
        revivePrompt.Text = "Press Again to Revive";
        revivePrompt.MouseFilter = Control.MouseFilterEnum.Ignore;
        revivePrompt.AddFontOverride("font", Unit.getNumberFont());
        GetNode("/root/Control").AddChild(revivePrompt);
        revivePrompt.RectGlobalPosition = minion.RectGlobalPosition + minion.RectSize / 2 - revivePrompt.GetMinimumSize() / 2;
    }

    private void clearRevivePrompt()
    {
        reviveCandidate = null;
        revivePrompt?.QueueFree();
        revivePrompt = null;
    }

    private void selectMinion(Minion minion)
    {
        clearRevivePrompt();
        selectedMinion?.setSelected(false);
        selectedMinion = minion;
        selectedMinion?.setSelected(true);
    }

    private void showStartScreen()
    {
        GetTree().Paused = true;
        PackedScene startScene = GD.Load<PackedScene>("res://Scenes/StartScreen.tscn");
        startScreen = (CanvasLayer)startScene.Instance();
        AddChild(startScreen);
        showStartPage();
    }

    private void showStartPage()
    {
        startScreen.GetNode<TextureRect>("Title").Texture = GD.Load<Texture>(startPages[startPage]);
    }

    private void advanceStartScreen()
    {
        startPage++;
        if (startPage < startPages.Length)
        {
            showStartPage();
            return;
        }

        hasSeenStartScreen = true;
        startScreen.QueueFree();
        startScreen = null;
        GetTree().Paused = false;
    }

    //signals
    public void eventRecieved(InputEvent e)
    {
        // GD.Print(e);
    }
    public void mouseEntered(Node node)
    {
        // GD.Print("Mouse Entered " + node.Name);
        if (node is Control)
        {
            // GD.Print("Tracking node: " + node.Name);
            mouseTrackedNode = (Control)node;
        }

    }

    public void enemyDeathSignalRecieved(Enemy enemy)
    {
        // GD.Print("Enemy Death Signal Recieved for " + enemy.Name);
        enemyList.Remove(enemy);
        if (mouseTrackedNode == enemy)
        {
            mouseTrackedNode = null;
        }
        minionList.ForEach(m =>
        {
            if(m.target == enemy)
            {
                m.target = automaticTarget(); 
                m.setAction(NextAction.AUTO);
            }
        });
        replaceWithSlot(enemy);
    }

    public void portalDeathSignalRecieved()
    {
        // GD.Print("Portal Death Signal Recieved");
        portal.respawnTimer.Stop();
        //deferred so the portal finishes dying before it gets reset
        CallDeferred(nameof(showUpgradeMenu));
    }

    //pauses the game and offers an upgrade on each card
    public void showUpgradeMenu()
    {
        if (isGameOver)
        {
            return;
        }

        isUpgradePromptUp = true;
        GetTree().Paused = true;
        PackedScene menuScene = GD.Load<PackedScene>("res://Scenes/UpgradeMenu.tscn");
        upgradeMenu = (CanvasLayer)menuScene.Instance();
        AddChild(upgradeMenu);

        List<Unit> friendlies = minionList.Cast<Unit>().ToList();
        friendlies.Add(player);
        //shuffled so the cards never show the same upgrade twice
        List<Modifier> choices = Database.FriendlyModifiers.OrderBy(x => random.Next()).ToList();
        int index = 0;

        foreach (Node child in upgradeMenu.GetNode("Control/Card Container").GetChildren())
        {
            if (child is UpgradeCard card)
            {
                Modifier modifier = choices[index++];
                List<Unit> targets = friendlies.Where(x => modifier.targetType.IsInstanceOfType(x)).ToList();
                card.modifier = modifier;
                card.target = targets[random.Next(targets.Count)];
                card.setModifier();
                card.Connect("pressed", this, nameof(upgradeChosen), new Godot.Collections.Array() { card });
            }
        }
    }

    public void upgradeChosen(UpgradeCard card)
    {
        if (!isUpgradePromptUp)
        {
            return;
        }
        isUpgradePromptUp = false;

        card.modifier.modifierEffect(card.target);
        if (card.target is Minion minion)
        {
            minion.refreshStats();
        }
        else if (card.target is Player p)
        {
            p.refreshStats();
        }

        upgradeMenu.QueueFree();
        GetTree().Paused = false;
        startNextLevel();
    }

    public void startNextLevel()
    {
        if (isGameOver)
        {
            return;
        }

        clearRevivePrompt();
        nextLevel();

        //remove any surviving enemies
        enemyList.ToList().ForEach(e =>
        {
            enemyList.Remove(e);
            replaceWithSlot(e);
        });
        mouseTrackedNode = null;

        minionList.ForEach(m => m.resetForLevel());
        player.resetForLevel();
        portal.resetForLevel(level);

        while (emptySlots.Count > 0)
        {
            spawnEnemy();
        }
    }

    public void respawnPortalSignalRecieved()
    {
        // GD.Print("Portal Signal Recieved");
        if (portal.isDead || portal.currentHp <= 0)
        {
            return;
        }

        if (emptySlots.Count > 0)
        {
            spawnEnemy();
        }
        else
        {
            //all slots are full, heal the enemies and the portal
            enemyList.ForEach(e => healEnemy(e));
            healEnemy(portal);
        }
    }

    private void registerEnemy(Enemy enemy)
    {
        enemy.Connect("emitDeathSignal", this, nameof(enemyDeathSignalRecieved));
        enemy.Connect("gui_input", this, nameof(eventRecieved));
        enemy.Connect("mouse_entered", this, nameof(mouseEntered), new Godot.Collections.Array() { enemy });
        enemyList.Add(enemy);
    }

    //swaps a dead enemy for a blank control so the row doesn't shift
    private void replaceWithSlot(Enemy enemy)
    {
        Control slot = new Control();
        slot.RectMinSize = enemy.RectMinSize;
        slot.SizeFlagsHorizontal = enemy.SizeFlagsHorizontal;
        slot.SizeFlagsVertical = enemy.SizeFlagsVertical;
        slot.MouseFilter = Control.MouseFilterEnum.Ignore;

        Node row = enemy.GetParent();
        row.AddChild(slot);
        row.MoveChild(slot, enemy.GetIndex());
        row.RemoveChild(enemy);
        enemy.QueueFree();
        emptySlots.Add(slot);
    }

    private void spawnEnemy()
    {
        Control slot = emptySlots[random.Next(emptySlots.Count)];
        PackedScene scene = enemyScenes[random.Next(enemyScenes.Count)];
        Enemy enemy = (Enemy)scene.Instance();
        enemy.applyModifiers(activeModifiers);

        Node row = slot.GetParent();
        row.AddChild(enemy);
        row.MoveChild(enemy, slot.GetIndex());
        row.RemoveChild(slot);
        slot.QueueFree();
        emptySlots.Remove(slot);
        registerEnemy(enemy);

        //minions can't stay on the portal while enemies are alive
        minionList.ForEach(m =>
        {
            if (m.target == portal)
            {
                m.target = automaticTarget();
                m.setAction(NextAction.AUTO);
            }
        });
    }

    public void nextLevel()
    {
        level++;
        updateLevelCounter();
        List<Modifier> available = Database.EnemyModifiers.Where(x => x.minLevel <= level).ToList();
        int count = level >= DOUBLE_MODIFIER_LEVEL ? 2 : 1;
        for (int i = 0; i < count; i++)
        {
            activeModifiers.Add(available[random.Next(available.Count)]);
        }
    }

    private void updateLevelCounter()
    {
        GetNode<RichTextLabel>("/root/Control/Level counter").Text = "Level " + level;
    }

    private void healEnemy(Enemy enemy)
    {
        if (enemy.currentHp > 0)
        {
            enemy.currentHp = Math.Min(enemy.currentHp + enemy.hp * RESPAWN_HEAL_PERCENT, enemy.hp);
        }
    }

    public void reviveSignalRecived()
    {
        
    }

    public void gameOverSignalRecieved()
    {
        isGameOver = true;
        GetTree().Paused = true;
        PackedScene gameOverScene = GD.Load<PackedScene>("res://Scenes/GameOver.tscn");
        AddChild(gameOverScene.Instance());
    }


    public void attackFromMinionRecieved(NextAction action, Minion minion)
    {
        if (minion.target == null)
        {

            minion.target = automaticTarget();
            minion.setAction(NextAction.AUTO);
            action = NextAction.AUTO;

        }

        if (minion.target != null)
        {
            minion.thrust();
        }

        // GD.Print("Attack received from " + minion.Name + " with action " + action);
        if (action == NextAction.ABILITY_1)
        {

            minion.ability1(minion.target, minion);
            //abilities are cast once per press
            minion.setAction(NextAction.AUTO);
        }
        else if (action == NextAction.ABILITY_2)
        {
            minion.ability2(minion.target, minion);
            minion.setAction(NextAction.AUTO);
        }
        else
        {
            // GD.Print(minion.Name + " attacks " + minion.target.Name);
            minion.target.calculateDamage(minion.damagePerAttack);
        }
    }


    public void manualTarget()
    {

    }

    //misc
    public Enemy automaticTarget()
    {
        //target lowest HP
        Enemy target = enemyList
                        .Where(x => x.currentHp > 0)
                        .OrderBy(x => x.currentHp)
                        .FirstOrDefault();
        if (target != null)
        {
            // GD.Print("Automatic Target chosen: " + target.Name);
            return target;
        }
        else if(portal != null && !portal.isDead && portal.currentHp > 0)
        {
            // GD.Print("No enemies found, targeting portal");
            return portal;
        }
        else
        {
        // GD.Print("No enemies found");
        return null;
        }
        
    }
}
