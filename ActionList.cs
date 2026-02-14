using System.Collections.Generic;

namespace ReforgerHotasConfig {
    public static class ActionList {
        public static List<ActionItem> AllActions = new List<ActionItem> {
            new ActionItem { Name = "HelicopterCollectiveIncrease", FilterPreset = "up", DefaultHint = "Increase altitude (raise collective)", Hardware = "throttle", Importance = "critical" },
            new ActionItem { Name = "HelicopterCollectiveDecrease", FilterPreset = "down", DefaultHint = "Decrease altitude (lower collective)", Hardware = "throttle", Importance = "critical" },
            new ActionItem { Name = "HelicopterAntiTorqueLeft", FilterPreset = "left", DefaultHint = "Yaw left (left pedal)", Hardware = "pedals", Importance = "critical" },
            new ActionItem { Name = "HelicopterAntiTorqueRight", FilterPreset = "right", DefaultHint = "Yaw right (right pedal)", Hardware = "pedals", Importance = "critical" },
            new ActionItem { Name = "HelicopterCyclicForward", FilterPreset = "forward", DefaultHint = "Pitch nose down (move forward)", Hardware = "stick", Importance = "critical" },
            new ActionItem { Name = "HelicopterCyclicBack", FilterPreset = "back", DefaultHint = "Pitch nose up (slow down)", Hardware = "stick", Importance = "critical" },
            new ActionItem { Name = "HelicopterCyclicLeft", FilterPreset = "left", DefaultHint = "Roll left (move sideways left)", Hardware = "stick", Importance = "critical" },
            new ActionItem { Name = "HelicopterCyclicRight", FilterPreset = "right", DefaultHint = "Roll right (move sideways right)", Hardware = "stick", Importance = "critical" },
            
            new ActionItem { Name = "HelicopterWheelBrake", FilterPreset = "pressed", DefaultHint = "Apply brakes (momentary)", Hardware = "pedals", Importance = "important" },
            new ActionItem { Name = "HelicopterWheelBrakePersistent", FilterPreset = "pressed", DefaultHint = "Parking brake (toggle)", Hardware = "button", Importance = "important" },
            new ActionItem { Name = "HelicopterAutohoverToggle", FilterPreset = "click", DefaultHint = "Auto-hover stabilization", Hardware = "button", Importance = "important" },
            
            new ActionItem { Name = "HelicopterEngineStart", FilterPreset = "hold", DefaultHint = "Start engine and rotors", Hardware = "button", Importance = "critical" },
            new ActionItem { Name = "HelicopterEngineStop", FilterPreset = "click", DefaultHint = "Stop engine and rotors", Hardware = "button", Importance = "critical" },
            
            new ActionItem { Name = "CharacterFire", FilterPreset = "hold", DefaultHint = "Fire primary weapon", Hardware = "trigger", Importance = "critical" },
            new ActionItem { Name = "CharacterNextWeapon", FilterPreset = "click", DefaultHint = "Switch to next weapon", Hardware = "hat", Importance = "important" },
            
            new ActionItem { Name = "TurretFire", FilterPreset = "hold", DefaultHint = "Fire turret weapon", Hardware = "trigger", Importance = "important" },
            new ActionItem { Name = "TurretRotateLeft", FilterPreset = "left", DefaultHint = "Rotate turret left", Hardware = "stick", Importance = "important" },
            new ActionItem { Name = "TurretRotateRight", FilterPreset = "right", DefaultHint = "Rotate turret right", Hardware = "stick", Importance = "important" },
            new ActionItem { Name = "TurretAimUp", FilterPreset = "up", DefaultHint = "Elevate turret up", Hardware = "stick", Importance = "important" },
            new ActionItem { Name = "TurretAimDown", FilterPreset = "down", DefaultHint = "Depress turret down", Hardware = "stick", Importance = "important" },
            
            new ActionItem { Name = "VehicleFire", FilterPreset = "hold", DefaultHint = "Fire vehicle weapon", Hardware = "trigger", Importance = "important" },
            
            new ActionItem { Name = "WeaponSwitchOptics", FilterPreset = "click", DefaultHint = "Change zoom/magnification", Hardware = "button", Importance = "important" },
            new ActionItem { Name = "FocusToggle", FilterPreset = "click", DefaultHint = "Toggle focused aim/scope", Hardware = "button", Importance = "optional" },
            
            new ActionItem { Name = "Freelook", FilterPreset = "hold", DefaultHint = "Hold to look around freely", Hardware = "button", Importance = "important" },
            new ActionItem { Name = "FreelookReset", FilterPreset = "click", DefaultHint = "Reset view to center", Hardware = "button", Importance = "optional" },
            
            new ActionItem { Name = "VONDirectToggle", FilterPreset = "click", DefaultHint = "Toggle voice chat (push-to-talk)", Hardware = "button", Importance = "important" },
            new ActionItem { Name = "VONChannel", FilterPreset = "hold", DefaultHint = "Hold to talk on radio channel", Hardware = "button", Importance = "important" },
            
            new ActionItem { Name = "GadgetMap", FilterPreset = "select", DefaultHint = "Open/close map", Hardware = "button", Importance = "important" },
            new ActionItem { Name = "PerformAction", FilterPreset = "pressed", DefaultHint = "Context action (interact, reload, etc.)", Hardware = "button", Importance = "important" },
            new ActionItem { Name = "SelectAction", FilterPreset = "previous", DefaultHint = "Cycle through available actions", Hardware = "button", Importance = "optional" },
            new ActionItem { Name = "GetOut", FilterPreset = "click", DefaultHint = "Exit vehicle safely", Hardware = "button", Importance = "important" },
            
            // WCS Actions
             new ActionItem { Name = "WCS_Armament_CycleWeapon", FilterPreset = "click", DefaultHint = "Cycle to next weapon (pilot/vehicle weapons)", Hardware = "button", Importance = "important" },
             new ActionItem { Name = "WCS_Armament_DeployFlares", FilterPreset = "hold", DefaultHint = "Deploy flares (countermeasure)", Hardware = "button", Importance = "optional" },
             new ActionItem { Name = "WCS_Armament_DeployChaffs", FilterPreset = "hold", DefaultHint = "Deploy chaff (countermeasure)", Hardware = "button", Importance = "optional" },
             new ActionItem { Name = "WCS_Armament_TurretStabilizationToggle", FilterPreset = "click", DefaultHint = "Toggle turret stabilization", Hardware = "button", Importance = "optional" },
             new ActionItem { Name = "WCS_Armament_VehicleAim", FilterPreset = "hold", DefaultHint = "Vehicle aim mode", Hardware = "button", Importance = "optional" },
             new ActionItem { Name = "WCS_Armament_CycleWeaponFireMode", FilterPreset = "click", DefaultHint = "Cycle weapon fire mode", Hardware = "button", Importance = "optional" },
             new ActionItem { Name = "WCS_Armament_ActivateLock", FilterPreset = "hold", DefaultHint = "Activate weapon lock", Hardware = "button", Importance = "optional" },
             new ActionItem { Name = "WCS_Armament_DeploySmoke", FilterPreset = "hold", DefaultHint = "Deploy smoke (countermeasure)", Hardware = "button", Importance = "optional" },
             new ActionItem { Name = "WCS_Armament_RadarToggle", FilterPreset = "click", DefaultHint = "Toggle radar", Hardware = "button", Importance = "optional" },
             
             // Missing Actions Added
             new ActionItem { Name = "HelicopterLightsTaxiToggle", FilterPreset = "toggle", DefaultHint = "Taxi lights (ground operations)", Hardware = "switch", Importance = "optional" },
             new ActionItem { Name = "HelicopterLightsLandingToggle", FilterPreset = "toggle", DefaultHint = "Landing lights (approach)", Hardware = "switch", Importance = "optional" },
             new ActionItem { Name = "HelicopterFire", FilterPreset = "hold", DefaultHint = "Fire heli weapon", Hardware = "trigger", Importance = "important" },
             
             new ActionItem { Name = "CharacterNextFireMode", FilterPreset = "click", DefaultHint = "Change fire mode (single/burst/auto)", Hardware = "button", Importance = "important" },
             new ActionItem { Name = "CharacterNextMuzzle", FilterPreset = "click", DefaultHint = "Switch muzzle attachment or barrel", Hardware = "button", Importance = "optional" },
             
             new ActionItem { Name = "TurretReload", FilterPreset = "click", DefaultHint = "Reload turret weapon", Hardware = "button", Importance = "important" },
             new ActionItem { Name = "TurretNextWeapon", FilterPreset = "click", DefaultHint = "Cycle turret weapons", Hardware = "hat", Importance = "important" },
             new ActionItem { Name = "TurretNextFireMode", FilterPreset = "click", DefaultHint = "Change turret fire mode", Hardware = "button", Importance = "optional" },
             new ActionItem { Name = "TurretADS", FilterPreset = "click", DefaultHint = "Aim down sights (toggle)", Hardware = "button", Importance = "optional" },
             new ActionItem { Name = "TurretADSHold", FilterPreset = "hold", DefaultHint = "Aim down sights (hold)", Hardware = "button", Importance = "optional" },
             new ActionItem { Name = "TurretAimLeft", FilterPreset = "left", DefaultHint = "Fine aim left", Hardware = "stick", Importance = "optional" },
             new ActionItem { Name = "TurretAimRight", FilterPreset = "right", DefaultHint = "Fine aim right", Hardware = "stick", Importance = "optional" },
             new ActionItem { Name = "TurretWeaponNextRippleQuantity", FilterPreset = "click", DefaultHint = "Cycle weapon ripple quantity", Hardware = "button", Importance = "optional" },

             new ActionItem { Name = "WeaponToggleSightsIllumination", FilterPreset = "click", DefaultHint = "Toggle reticle illumination", Hardware = "button", Importance = "optional" },
             
             new ActionItem { Name = "FreelookUp", FilterPreset = "up", DefaultHint = "Look up", Hardware = "hat", Importance = "optional" },
             new ActionItem { Name = "FreelookDown", FilterPreset = "down", DefaultHint = "Look down", Hardware = "hat", Importance = "optional" },
             new ActionItem { Name = "FreelookLeft", FilterPreset = "left", DefaultHint = "Look left", Hardware = "hat", Importance = "optional" },
             new ActionItem { Name = "FreelookRight", FilterPreset = "right", DefaultHint = "Look right", Hardware = "hat", Importance = "optional" },
             
             new ActionItem { Name = "JumpOut", FilterPreset = "click", DefaultHint = "Emergency eject (dangerous!)", Hardware = "button", Importance = "optional" },
             
             new ActionItem { Name = "WCS_Armament_FireContinuousSmokeDispenser", FilterPreset = "hold", DefaultHint = "Fire continuous smoke dispenser", Hardware = "button", Importance = "optional" }
        };
    }
}
