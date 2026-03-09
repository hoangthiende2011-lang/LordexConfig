TPSAimAssist aimAssist = new TPSAimAssist();

void Update()
{
    bool fireHeld = Input.GetButton("Fire");

    aimAssist.UpdateAim(fireHeld);
}