[Setup]
AppId=VibeForgeLab.Mivu
AppName=Mivu
AppVersion=1.8.0
VersionInfoVersion=1.8.0.0
AppPublisher=VibeForgeLab
AppCopyright=© 2026 VibeForgeLab. All rights reserved.
VersionInfoCompany=VibeForgeLab
VersionInfoDescription=Mivu — Desktop Learning Assistant Setup
VersionInfoCopyright=© 2026 VibeForgeLab. All rights reserved.
VersionInfoProductName=Mivu
VersionInfoProductTextVersion=1.8.0
VersionInfoTextVersion=1.8.0
AppPublisherURL=https://github.com/VibeForgeLab/Mivu
DefaultDirName={localappdata}\Programs\Mivu
DisableDirPage=no
UsePreviousAppDir=yes
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.17763
WizardStyle=modern
SetupIconFile=src\Assets\mivu.ico
UninstallDisplayIcon={app}\mivu.ico
OutputBaseFilename=MivuSetup
OutputDir=dist
Compression=lzma2/fast
SolidCompression=yes
CloseApplications=yes
RestartApplications=no
AllowNoIcons=yes
[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"; LicenseFile: "terms\en.txt"
Name: "russian"; MessagesFile: "compiler:Languages\Russian.isl"; LicenseFile: "terms\ru.txt"
Name: "spanish"; MessagesFile: "compiler:Languages\Spanish.isl"; LicenseFile: "terms\es.txt"
Name: "chinese"; MessagesFile: "compiler:Languages\ChineseSimplified.isl"; LicenseFile: "terms\zh.txt"
Name: "japanese"; MessagesFile: "compiler:Languages\Japanese.isl"; LicenseFile: "terms\ja.txt"
Name: "german"; MessagesFile: "compiler:Languages\German.isl"; LicenseFile: "terms\de.txt"
Name: "french"; MessagesFile: "compiler:Languages\French.isl"; LicenseFile: "terms\fr.txt"
Name: "portuguese"; MessagesFile: "compiler:Languages\BrazilianPortuguese.isl"; LicenseFile: "terms\pt.txt"
[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; Flags: unchecked
[Files]
Source: "terms\*.txt"; DestDir: "{app}\terms"; Flags: ignoreversion
Source: "artifacts\portable\Mivu.exe"; DestDir: "{app}"; Flags: ignoreversion
Source: "example.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "LICENSE*"; DestDir: "{app}"; Flags: ignoreversion
Source: "src\Assets\mivu.ico"; DestDir: "{app}"; Flags: ignoreversion
[Icons]
Name: "{userprograms}\Mivu"; Filename: "{app}\Mivu.exe"; IconFilename: "{app}\mivu.ico"
Name: "{userdesktop}\Mivu"; Filename: "{app}\Mivu.exe"; IconFilename: "{app}\mivu.ico"; Tasks: desktopicon
Name: "{userstartup}\Mivu"; Filename: "{app}\Mivu.exe"; Parameters: "--startup"; WorkingDir: "{app}"; IconFilename: "{app}\mivu.ico"; Check: HasStartup
[UninstallDelete]
Type: files; Name: "{userstartup}\Mivu.lnk"
[Run]
Filename: "{app}\Mivu.exe"; Description: "{cm:LaunchProgram,Mivu}"; Flags: nowait postinstall
Filename: "{app}\Mivu.exe"; Flags: nowait; Check: WizardSilent
[Code]
var
  Consent: TNewCheckBox;
  UpdateInstall: TNewButton;
  UpdatePath: TNewEdit;

function HasStartup(): Boolean;
begin
  Result := FileExists(ExpandConstant('{userstartup}\Mivu.lnk'));
end;

function InitializeSetup(): Boolean;
begin
  Result := (not WizardSilent) or (ExpandConstant('{param:UPDATE|0}') = '1');
end;

procedure UpdateAcceptClick(Sender: TObject);
begin
  UpdateInstall.Enabled := TNewCheckBox(Sender).Checked;
end;

procedure BrowseUpdate(Sender: TObject);
var
  Folder: String;
begin
  Folder := UpdatePath.Text;
  if BrowseForFolder(SetupMessage(msgWizardSelectDir), Folder, True) then
    UpdatePath.Text := Folder;
end;

function AskOnUpdate(): Boolean;
var
  Form: TSetupForm;
  Terms: TNewMemo;
  Check: TNewCheckBox;
  OKButton, CancelBtn, Browse: TNewButton;
begin
  Form := CreateCustomForm(580,474,False,True);
  try
    Form.Caption := 'Mivu 1.8.0';
    Form.ClientWidth := ScaleX(580);
    Form.ClientHeight := ScaleY(474);
    Form.Position := poScreenCenter;
    Terms := TNewMemo.Create(Form);
    Terms.Parent := Form;
    Terms.SetBounds(ScaleX(14), ScaleY(14), ScaleX(552), ScaleY(310));
    Terms.ReadOnly := True;
    Terms.ScrollBars := ssVertical;
    Terms.WordWrap := True;
    Terms.Text := WizardForm.LicenseMemo.Text;
    Terms.SelStart := 0;
    Check := TNewCheckBox.Create(Form);
    Check.Parent := Form;
    Check.SetBounds(ScaleX(14), ScaleY(332), ScaleX(552), ScaleY(30));
    Check.Caption := Consent.Caption;
    Check.Checked := False;
    UpdatePath := TNewEdit.Create(Form);
    UpdatePath.Parent := Form;
    UpdatePath.SetBounds(ScaleX(14), ScaleY(376), ScaleX(418), ScaleY(26));
    UpdatePath.Text := WizardForm.DirEdit.Text;
    Browse := TNewButton.Create(Form);
    Browse.Parent := Form;
    Browse.SetBounds(ScaleX(440), ScaleY(374), ScaleX(126), ScaleY(30));
    Browse.Caption := SetupMessage(msgButtonBrowse);
    Browse.OnClick := @BrowseUpdate;
    OKButton := TNewButton.Create(Form);
    UpdateInstall := OKButton;
    OKButton.Parent := Form;
    OKButton.SetBounds(ScaleX(254), ScaleY(428), ScaleX(150), ScaleY(30));
    OKButton.Caption := SetupMessage(msgButtonInstall);
    OKButton.Enabled := False;
    OKButton.ModalResult := mrOk;
    CancelBtn := TNewButton.Create(Form);
    CancelBtn.Parent := Form;
    CancelBtn.SetBounds(ScaleX(416), ScaleY(428), ScaleX(150), ScaleY(30));
    CancelBtn.Caption := SetupMessage(msgButtonCancel);
    CancelBtn.Cancel := True;
    CancelBtn.ModalResult := mrCancel;
    Check.OnClick := @UpdateAcceptClick;
    Result := (Length(Terms.Text) > 0) and (Form.ShowModal = mrOk) and Check.Checked;
    if Result then WizardForm.DirEdit.Text := Trim(UpdatePath.Text);
  finally
    Form.Free;
  end;
end;

procedure ConsentChanged(Sender: TObject);
begin
  WizardForm.LicenseAcceptedRadio.Checked := Consent.Checked;
  WizardForm.LicenseNotAcceptedRadio.Checked := not Consent.Checked;
  WizardForm.NextButton.Enabled := Consent.Checked;
end;

procedure InitializeWizard();
begin
  WizardForm.LicenseAcceptedRadio.Visible := False;
  WizardForm.LicenseNotAcceptedRadio.Visible := False;
  Consent := TNewCheckBox.Create(WizardForm);
  Consent.Parent := WizardForm.LicenseAcceptedRadio.Parent;
  Consent.SetBounds(WizardForm.LicenseAcceptedRadio.Left, WizardForm.LicenseAcceptedRadio.Top,
    WizardForm.LicenseAcceptedRadio.Width, WizardForm.LicenseAcceptedRadio.Height);
  Consent.Caption := WizardForm.LicenseAcceptedRadio.Caption;
  Consent.Anchors := [akLeft, akRight, akBottom];
  Consent.Checked := False;
  Consent.OnClick := @ConsentChanged;
  if WizardSilent then begin
    if not AskOnUpdate() then Abort;
    Consent.Checked := True;
    ConsentChanged(Consent);
  end;
end;

procedure CurPageChanged(CurPageID: Integer);
begin
  if CurPageID = wpLicense then
    ConsentChanged(Consent);
end;

function NextButtonClick(CurPageID: Integer): Boolean;
begin
  Result := (CurPageID <> wpLicense) or Consent.Checked;
end;

function PrepareToInstall(var NeedsRestart: Boolean): String;
begin
  Result := '';
  if not Consent.Checked then
    Result := Consent.Caption;
end;
