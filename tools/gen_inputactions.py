"""Generates BTC_Controls.inputactions (Unity Input System JSON). Deterministic GUIDs."""
import json, sys, uuid

NS = uuid.UUID("6b1f3c2e-8a5d-4c1e-9f00-b7c17e0000aa")
def gid(*parts): return str(uuid.uuid5(NS, "/".join(parts)))

def action(m, name, typ, ctrl):
    return {"name": name, "type": typ, "id": gid(m, name), "expectedControlType": ctrl,
            "processors": "", "interactions": "", "initialStateCheck": typ == "Value"}

def bind(m, act, path, idx, name="", composite=False, part=False, groups=""):
    return {"name": name, "id": gid(m, act, str(idx), path or name), "path": path, "interactions": "",
            "processors": "", "groups": groups, "action": act, "isComposite": composite, "isPartOfComposite": part}

class Map:
    def __init__(self, name): self.name, self.actions, self.bindings, self.i = name, [], [], 0
    def act(self, name, typ, ctrl): self.actions.append(action(self.name, name, typ, ctrl))
    def b(self, act, path): self.i += 1; self.bindings.append(bind(self.name, act, path, self.i))
    def vec2(self, act, label, up, down, left, right):
        self.i += 1; self.bindings.append(bind(self.name, act, "2DVector", self.i, label, composite=True))
        for n, p in (("up", up), ("down", down), ("left", left), ("right", right)):
            self.i += 1; self.bindings.append(bind(self.name, act, p, self.i, n, part=True))
    def axis(self, act, label, neg, pos):
        self.i += 1; self.bindings.append(bind(self.name, act, "1DAxis", self.i, label, composite=True))
        for n, p in (("negative", neg), ("positive", pos)):
            self.i += 1; self.bindings.append(bind(self.name, act, p, self.i, n, part=True))
    def json(self): return {"name": self.name, "id": gid(self.name), "actions": self.actions, "bindings": self.bindings}

g = Map("Global")
g.act("Pause", "Button", "Button")
for p in ("<Keyboard>/escape", "<Keyboard>/p", "<Gamepad>/start"): g.b("Pause", p)

pl = Map("Player")
pl.act("Move", "Value", "Vector2"); pl.act("Look", "Value", "Vector2")
pl.act("LookKeys", "Value", "Vector2"); pl.act("Zoom", "Value", "Axis")
for a in ("Sprint", "Jump", "Interact", "EnterVehicle", "Scan", "Map", "Phone", "Throw", "Fire", "Aim", "Reload",
          "Dodge", "Focus", "Grenade", "Weapon1", "Weapon2", "NextWeapon"): pl.act(a, "Button", "Button")
pl.vec2("Move", "WASD", "<Keyboard>/w", "<Keyboard>/s", "<Keyboard>/a", "<Keyboard>/d")
# Arrow keys rotate the camera (touchpad-friendly alternative to mouse look)
pl.vec2("LookKeys", "Arrows", "<Keyboard>/upArrow", "<Keyboard>/downArrow", "<Keyboard>/leftArrow", "<Keyboard>/rightArrow")
pl.b("Zoom", "<Mouse>/scroll/y")
pl.b("Throw", "<Mouse>/leftButton"); pl.b("Throw", "<Gamepad>/rightTrigger")
pl.b("Move", "<Gamepad>/leftStick")
pl.b("Look", "<Mouse>/delta"); pl.b("Look", "<Gamepad>/rightStick")
pl.b("Sprint", "<Keyboard>/leftShift"); pl.b("Sprint", "<Gamepad>/leftStickPress")
pl.b("Jump", "<Keyboard>/space"); pl.b("Jump", "<Gamepad>/buttonSouth")
pl.b("Interact", "<Keyboard>/e"); pl.b("Interact", "<Gamepad>/buttonWest")
pl.b("EnterVehicle", "<Keyboard>/f"); pl.b("EnterVehicle", "<Gamepad>/buttonNorth")
pl.b("Scan", "<Keyboard>/q"); pl.b("Scan", "<Gamepad>/rightShoulder")
pl.b("Map", "<Keyboard>/m"); pl.b("Map", "<Gamepad>/select")
pl.b("Phone", "<Keyboard>/tab"); pl.b("Phone", "<Gamepad>/dpad/up")
# PART 8: gunplay (LMB also throws a held can: the throwable wins while one is held)
pl.b("Fire", "<Mouse>/leftButton"); pl.b("Fire", "<Gamepad>/rightTrigger")
pl.b("Aim", "<Mouse>/rightButton"); pl.b("Aim", "<Gamepad>/leftTrigger")
pl.b("Reload", "<Keyboard>/r"); pl.b("Reload", "<Gamepad>/buttonEast")
# PART 10: abilities + weapon slots
pl.b("Dodge", "<Keyboard>/c"); pl.b("Dodge", "<Keyboard>/leftCtrl"); pl.b("Dodge", "<Gamepad>/rightStickPress")
pl.b("Focus", "<Keyboard>/v"); pl.b("Focus", "<Gamepad>/dpad/left")
pl.b("Grenade", "<Keyboard>/g"); pl.b("Grenade", "<Gamepad>/leftShoulder")
pl.b("Weapon1", "<Keyboard>/1"); pl.b("Weapon2", "<Keyboard>/2"); pl.b("NextWeapon", "<Gamepad>/dpad/right")

v = Map("Vehicle")
v.act("Throttle", "Value", "Axis"); v.act("Steer", "Value", "Axis"); v.act("Look", "Value", "Vector2")
for a in ("Handbrake", "ExitVehicle", "Horn", "Map", "ResetVehicle", "Shoot"): v.act(a, "Button", "Button")
v.axis("Throttle", "WS", "<Keyboard>/s", "<Keyboard>/w")
v.axis("Throttle", "ArrowsUD", "<Keyboard>/downArrow", "<Keyboard>/upArrow")
v.axis("Throttle", "Triggers", "<Gamepad>/leftTrigger", "<Gamepad>/rightTrigger")
v.axis("Steer", "AD", "<Keyboard>/a", "<Keyboard>/d")
v.axis("Steer", "ArrowsLR", "<Keyboard>/leftArrow", "<Keyboard>/rightArrow")
v.b("Steer", "<Gamepad>/leftStick/x")
v.b("Look", "<Mouse>/delta"); v.b("Look", "<Gamepad>/rightStick")
v.b("Handbrake", "<Keyboard>/space"); v.b("Handbrake", "<Gamepad>/buttonEast")
v.b("ExitVehicle", "<Keyboard>/f"); v.b("ExitVehicle", "<Gamepad>/buttonNorth")
v.b("Horn", "<Keyboard>/h"); v.b("Horn", "<Gamepad>/leftStickPress")
v.b("Map", "<Keyboard>/m"); v.b("Map", "<Gamepad>/select")
v.b("ResetVehicle", "<Keyboard>/r"); v.b("ResetVehicle", "<Gamepad>/dpad/down")   # PART 6: flip back onto the wheels
v.b("Shoot", "<Mouse>/leftButton"); v.b("Shoot", "<Gamepad>/rightShoulder")       # PART 9: shoot from the car

asset = {"name": "BTC_Controls", "maps": [g.json(), pl.json(), v.json()], "controlSchemes": []}
open(sys.argv[1], "w").write(json.dumps(asset, indent=4, ensure_ascii=False))
print("ok", sum(len(m["bindings"]) for m in asset["maps"]), "bindings")
