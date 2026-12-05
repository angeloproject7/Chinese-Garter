"""Draws the submission diagrams (PNG) from the actual Chinese Garter architecture.
Run:  python make_diagrams.py   (needs Pillow). Output: the PNG files next to this script.
Every box names a real scene, script, PlayerPrefs key or asset of the project."""
import math, os
from PIL import Image, ImageDraw, ImageFont

HERE = os.path.dirname(os.path.abspath(__file__))
FONT = 'C:/Windows/Fonts/segoeui.ttf'
BOLD = 'C:/Windows/Fonts/segoeuib.ttf'
COL = {'ui': '#FFF4D6', 'rule': '#DCEBFF', 'data': '#E3F5E1', 'store': '#F1E4FF', 'end': '#FFE0DC', 'ext': '#EEEEEE'}


class Diagram:
    def __init__(self, w, h, title):
        self.im = Image.new('RGB', (w, h), 'white')
        self.d = ImageDraw.Draw(self.im)
        self.f = ImageFont.truetype(FONT, 22)
        self.fs = ImageFont.truetype(FONT, 18)
        self.fb = ImageFont.truetype(BOLD, 23)
        self.boxes = {}
        self.d.text((30, 18), title, font=ImageFont.truetype(BOLD, 32), fill='#3A2A1A')

    def box(self, key, x, y, w, h, title, body='', kind='rule', shape='rect'):
        fill = COL[kind]
        if shape == 'db':
            self.d.rounded_rectangle((x, y, x + w, y + h), 30, fill=fill, outline='#5A4632', width=3)
            self.d.arc((x, y - 14, x + w, y + 28), 180, 360, fill='#5A4632', width=3)
        elif shape == 'diamond':
            cx, cy = x + w / 2, y + h / 2
            self.d.polygon([(cx, y), (x + w, cy), (cx, y + h), (x, cy)], fill=fill, outline='#5A4632')
            self.d.line([(cx, y), (x + w, cy), (cx, y + h), (x, cy), (cx, y)], fill='#5A4632', width=3)
        else:
            self.d.rounded_rectangle((x, y, x + w, y + h), 14, fill=fill, outline='#5A4632', width=3)
        lines = [(title, self.fb)] + [(t, self.fs) for t in body.split('\n') if t]
        total = sum(self.d.textbbox((0, 0), t, font=f)[3] + 4 for t, f in lines)
        ty = y + (h - total) / 2
        for t, f in lines:
            bb = self.d.textbbox((0, 0), t, font=f)
            self.d.text((x + (w - bb[2]) / 2, ty), t, font=f, fill='#222222')
            ty += bb[3] + 4
        self.boxes[key] = (x, y, w, h)

    def _edge(self, key, toward):
        x, y, w, h = self.boxes[key]
        cx, cy = x + w / 2, y + h / 2
        dx, dy = toward[0] - cx, toward[1] - cy
        if dx == 0 and dy == 0:
            return cx, cy
        sx = (w / 2) / abs(dx) if dx else 1e9
        sy = (h / 2) / abs(dy) if dy else 1e9
        s = min(sx, sy)
        return cx + dx * s, cy + dy * s

    def arrow(self, a, b, label='', via=None, color='#5A4632', dashed=False):
        ax, ay, aw, ah = self.boxes[a]
        bx, by, bw, bh = self.boxes[b]
        pts_mid = via or []
        first_target = pts_mid[0] if pts_mid else (bx + bw / 2, by + bh / 2)
        last_source = pts_mid[-1] if pts_mid else (ax + aw / 2, ay + ah / 2)
        p0 = self._edge(a, first_target)
        p1 = self._edge(b, last_source)
        pts = [p0] + pts_mid + [p1]
        for i in range(len(pts) - 1):
            if dashed:
                self._dash(pts[i], pts[i + 1], color)
            else:
                self.d.line([pts[i], pts[i + 1]], fill=color, width=3)
        (x1, y1), (x2, y2) = pts[-2], pts[-1]
        ang = math.atan2(y2 - y1, x2 - x1)
        L = 16
        self.d.polygon([(x2, y2), (x2 - L * math.cos(ang - 0.4), y2 - L * math.sin(ang - 0.4)),
                        (x2 - L * math.cos(ang + 0.4), y2 - L * math.sin(ang + 0.4))], fill=color)
        if label:
            i = (len(pts) - 1) // 2
            mx, my = (pts[i][0] + pts[i + 1][0]) / 2, (pts[i][1] + pts[i + 1][1]) / 2
            bb = self.d.textbbox((0, 0), label, font=self.fs)
            self.d.rectangle((mx - bb[2] / 2 - 4, my - bb[3] / 2 - 3, mx + bb[2] / 2 + 4, my + bb[3] / 2 + 3), fill='white')
            self.d.text((mx - bb[2] / 2, my - bb[3] / 2 - 2), label, font=self.fs, fill='#7A2E12')

    def _dash(self, p, q, color):
        n = int(math.dist(p, q) / 14)
        for i in range(0, n, 2):
            a = (p[0] + (q[0] - p[0]) * i / n, p[1] + (q[1] - p[1]) * i / n)
            b = (p[0] + (q[0] - p[0]) * (i + 1) / n, p[1] + (q[1] - p[1]) * (i + 1) / n)
            self.d.line([a, b], fill=color, width=3)

    def note(self, x, y, text):
        for i, t in enumerate(text.split('\n')):
            self.d.text((x, y + i * 26), t, font=self.fs, fill='#555555')

    def save(self, name):
        self.im.save(os.path.join(HERE, name))
        print('wrote', name)


def gameplay_loop():
    g = Diagram(1800, 1150, 'Chinese Garter - core gameplay loop (release 1.0.0: one game of 5 levels, 3 lives)')
    g.box('menu', 60, 110, 330, 120, 'Main Menu', 'MainMenu scene: PLAY,\nHOW TO PLAY, settings, PLAYER', 'ui')
    g.box('round', 520, 110, 400, 120, 'Level n starts', 'holders hold the band at\nstartHeight + (n-1) x heightStep', 'rule')
    g.box('act', 1050, 110, 400, 120, 'Player acts', 'joystick walk / BUWELO run-up\n(PlayerMovement)', 'rule')
    g.box('jump', 1050, 320, 400, 130, 'Jump attempt', 'JUMP: normal jump  |  SCISSOR\nCARTWHEEL / SIRKO: own movement\n(PlayerJump, AcrobaticTechnique)', 'rule')
    g.box('judge', 1080, 530, 340, 200, 'GarterDetector', 'feet above BandTop\nwhile between the fists?', 'rule', 'diamond')
    g.box('clear', 1420, 820, 340, 120, 'Cleared', '+100 score, NICE JUMP card\n(LevelCleared)', 'end')
    g.box('hit', 700, 820, 360, 120, 'Hit the garter', 'band twang, OUCH, -1 heart\n(LoseLife)', 'end')
    g.box('raise', 520, 320, 400, 120, 'CONTINUE', 'holders raise the band (~0.9 s);\ninput locked while raising', 'rule')
    g.box('win', 1420, 990, 340, 110, 'YOU WIN! (after level 5)', 'profile: RecordRun', 'end')
    g.box('over', 60, 820, 360, 120, 'TRY AGAIN! (0 hearts)', 'RETRY / MAIN MENU;\nprofile: RecordRun', 'end')
    g.arrow('menu', 'round', 'PLAY')
    g.arrow('round', 'act')
    g.arrow('act', 'jump', 'JUMP / skill button')
    g.arrow('jump', 'judge')
    g.arrow('judge', 'clear', 'yes')
    g.arrow('judge', 'hit', 'no')
    g.arrow('judge', 'act', 'not over the band:\nno verdict', via=[(1560, 630), (1560, 170)])
    g.arrow('clear', 'raise', 'levels 1-4', via=[(1590, 780), (720, 780)])
    g.arrow('raise', 'round')
    g.arrow('clear', 'win', 'level 5')
    g.arrow('hit', 'act', 'hearts left', via=[(985, 760), (985, 200)])
    g.arrow('hit', 'over', 'no hearts')
    g.arrow('over', 'round', 'RETRY', via=[(240, 280), (520, 280)])
    g.arrow('over', 'menu', 'MAIN MENU')
    g.note(60, 1000, 'Pause (button, Android back, app in background) can interrupt any state: PauseMenu sets timeScale 0.\n'
                     'Sources: GameManager (Gameplay region), GarterController, GarterDetector, PlayerJump, PlayerMovement.')
    g.save('W13_gameplay_loop.png')


def data_flow():
    g = Diagram(1800, 1000, 'Chinese Garter - player data flow (everything stays on the device)')
    g.box('ui', 60, 140, 360, 140, 'ProfileUI (menu)', 'PLAYER card: name entry,\nstats, RESET PROFILE', 'ui')
    g.box('gm', 60, 420, 360, 140, 'GameManager', 'end of run: score, levels\ncleared, won (RecordRun)', 'rule')
    g.box('pp', 640, 270, 420, 180, 'PlayerProfile', 'validate name, repair values,\nrefuse impossible results,\nrecover corrupted data', 'data')
    g.box('pref', 1270, 160, 460, 150, 'PlayerPrefs (device)', 'cg.profile.v1 (JSON)\ncg.profile.v1.corrupt (backup)', 'store', 'db')
    g.box('vol', 1270, 470, 460, 130, 'PlayerPrefs (device)', 'cg.musicVolume, cg.sfxVolume', 'store', 'db')
    g.box('audio', 640, 560, 420, 120, 'AudioManager / SettingsUI', 'volume steppers (0-100 %)', 'ui')
    g.box('diff', 60, 740, 360, 130, 'Difficulty assets', 'Resources/Difficulty/Normal.asset\n(read-only, shipped)', 'store', 'db')
    g.box('gs', 640, 760, 420, 110, 'GameSession (memory)', 'always Normal in 1.0.0', 'rule')
    g.box('net', 1270, 760, 460, 130, 'Network / server', 'NONE: no account, no cloud,\nno analytics call', 'ext')
    g.arrow('ui', 'pp', 'SetDisplayName / Reset')
    g.arrow('gm', 'pp', 'RecordRun')
    g.arrow('pp', 'pref', 'Save (JSON)')
    g.arrow('pref', 'pp', 'Load + validate', via=[(1180, 380)])
    g.arrow('pp', 'ui', 'Current, LastMessage', via=[(700, 180)])
    g.arrow('audio', 'vol', 'save / load')
    g.arrow('diff', 'gs')
    g.arrow('gs', 'gm', 'settings', via=[(540, 660)])
    g.arrow('pp', 'net', 'never', dashed=True, color='#B03A2E')
    g.note(60, 900, 'Retention: kept until RESET PROFILE (two taps within 3 s deletes both profile keys) or app uninstall.\n'
                    'Access: only this app on this device (Android app sandbox). No personal data beyond a chosen nickname.')
    g.save('W13_player_data_flow.png')


def service_integration():
    g = Diagram(1800, 880, 'PT5 - local player profile: component and integration')
    g.box('menu', 60, 130, 380, 130, 'MainMenu.ApplyTheme', 'builds the profile chip,\nPLAYER and CREDITS cards', 'ui')
    g.box('pui', 60, 380, 380, 150, 'ProfileUI', 'NameInput (filtered), SAVE NAME,\nRESET (confirm), messages', 'ui')
    g.box('pp', 640, 250, 480, 230, 'PlayerProfile (static)', 'Data: id, displayName, bestScore,\nhighestRound, gamesPlayed, wins,\nbest/lastDifficulty, created/updatedUtc\nValidateName / SetDisplayName\nRecordRun / ResetProfile / Load', 'data')
    g.box('st', 1320, 250, 420, 150, 'IStorage', 'PlayerPrefsStorage (game)\nMemoryStorage (tests)', 'store')
    g.box('pref', 1320, 520, 420, 130, 'PlayerPrefs', 'cg.profile.v1, .corrupt', 'store', 'db')
    g.box('gm', 640, 600, 480, 130, 'GameManager.RecordRunInProfile', 'called by FinishRun and on the last life', 'rule')
    g.box('test', 60, 650, 380, 140, 'PlayerProfileTests', '30 EditMode tests\n(TC_G01-03, TC_P01-12)', 'ext')
    g.arrow('menu', 'pui', 'creates')
    g.arrow('pui', 'pp', 'calls')
    g.arrow('pp', 'pui', 'Changed event', via=[(540, 300)])
    g.arrow('pp', 'st', 'Read / Write / Delete')
    g.arrow('st', 'pref')
    g.arrow('gm', 'pp', 'RecordRun')
    g.arrow('test', 'pp', 'UseStorage(MemoryStorage)', dashed=True)
    g.note(60, 820, 'No credentials, keys, tokens or service project IDs exist in the project (identity = random local id + nickname).')
    g.save('W13_PT5_service_integration.png')


def architecture():
    g = Diagram(1800, 1080, 'Chinese Garter 1.0.0 - architecture overview')
    g.box('ms', 60, 110, 420, 120, 'MainMenu.unity', 'MainMenu, ProfileUI, SettingsUI', 'ui')
    g.box('gs', 60, 300, 420, 120, 'Game.unity', 'GameManager (+ PauseMenu at runtime)', 'ui')
    g.box('ui', 640, 110, 460, 120, 'UITheme / SafeAreaFitter', 'palette, kit sprites, buttons, modals\n1920x1080 reference, Expand', 'ui')
    g.box('gmr', 640, 300, 460, 140, 'GameManager - Gameplay region', 'LevelCleared, ContinueToNextRound,\nLoseLife, FinishRun; HUD; cards', 'rule')
    g.box('gc', 1260, 110, 480, 140, 'GarterController', 'round height, upward sway, raise;\naims the GarterHolder arms', 'rule')
    g.box('hold', 1260, 320, 480, 120, 'GarterHolder x2 + HolderAnimator', 'fists on the band; moods', 'rule')
    g.box('det', 1260, 510, 480, 120, 'GarterDetector', 'one verdict per jump attempt', 'rule')
    g.box('pj', 640, 520, 460, 160, 'Player', 'PlayerMovement (walk, BUWELO)\nPlayerJump (jump, events)\nJumpTechniques, AcrobaticTechnique', 'rule')
    g.box('art', 640, 760, 460, 120, 'PlayerArtState', 'Animator: Idle, Run, Jump, Scissor,\nCartwheel, Sirko, Land, Hurt, Win', 'ui')
    g.box('joy', 60, 520, 420, 160, 'Controls', 'VirtualJoystick (move)\nJUMP + Skill_SCISSOR / CARTWHEEL /\nSIRKO buttons; keys for the editor', 'ui')
    g.box('data', 1260, 720, 480, 160, 'Data', 'PlayerProfile <- RecordRun (PlayerPrefs)\nAudioManager volumes\nDifficultySettings assets', 'data')
    g.box('ol', 60, 760, 420, 120, 'OrientationLock', 'landscape only, before the first scene', 'ext')
    g.arrow('ms', 'gs', 'PLAY')
    g.arrow('ms', 'ui')
    g.arrow('gs', 'gmr')
    g.arrow('gmr', 'gc', 'SetRound')
    g.arrow('gc', 'hold', 'AimAt')
    g.arrow('det', 'gmr', 'cleared / hit')
    g.arrow('pj', 'det', 'Jumped / Landed')
    g.arrow('joy', 'pj', 'SetMobileMove / JumpWith')
    g.arrow('pj', 'art', 'state')
    g.arrow('gmr', 'data', '', via=[(1190, 400), (1190, 800)])
    g.note(60, 950, 'Editor tools (not in the APK): SceneBaker, LandscapeArtBuilder, BrandingBuilder, AndroidBuild, TestRunHook, UIRoundedSpriteGenerator.')
    g.save('W17_architecture_overview.png')


if __name__ == '__main__':
    gameplay_loop()
    data_flow()
    service_integration()
    architecture()
