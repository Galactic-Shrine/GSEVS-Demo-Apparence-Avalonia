using System;
using System.IO;
using GalacticShrine.Apparence.Avalonia.Themes;
using GalacticShrine.Configuration;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.ApplicationLifetimes;
using Avalonia.Headless;
using Avalonia.Input;
using Avalonia.Input.Raw;
using Avalonia.Media;
using Avalonia.Media.Imaging;
using Avalonia.Interactivity;
using GalacticShrine.Apparence.Fenetres;
using GalacticShrine.Apparence.Graphisme;
using GalacticShrine.Apparence.Styles;
using GalacticShrine.Geometrie;
using Avalonia.Themes.Fluent2;
using GalacticShrine.Apparence.Avalonia.Convertisseurs;
using GalacticShrine.Apparence.Templates;
using GalacticShrine.Enumeration;
using GalacticShrine.Enumerations.Apparence;
using GalacticShrine.Structure;
using PaquetGsP = global::GalacticShrine.GsP.GsP;

namespace GalacticShrine.Apparence.Demo.Avalonia {

	internal static class Program {
		[STAThread]
		public static int Main(string[] Args) {
			AppBuilder Configuration = AppBuilder.Configure<DemoApp>();
			if(Args.Length == 1 && Args[0] == "--smoke-test") {
				Configuration.UseSkia().UseHeadless(new AvaloniaHeadlessPlatformOptions { UseHeadlessDrawing = false }).SetupWithoutStarting();
				using var Verification = new VerificationFenetre();
				VerificationPack.Verifier("Sombre", 1, true);
				VerificationPack.Verifier("Lumineux", 2, false, GripSombre: true);
				VerificationPack.Verifier("Sombre", 3, false, Coins: CoinsArrondisGsP.HautGauche | CoinsArrondisGsP.BasDroite);
				VerificationCadreLinux.Verifier("Sombre");
				VerificationCadreLinux.Verifier("Lumineux");
				return 0;
			}
			DemoApp.PackDemande = DemoApp.CheminPack("Sombre");
			for(int Index = 0; Index < Args.Length; Index++) {
				if(Args[Index] == "--pack" && Index + 1 < Args.Length) { DemoApp.PackDemande = Args[++Index]; }
				else if(Args[Index] == "--ombre-arrondie") { DemoApp.OmbreArrondie = true; }
			}
			return Configuration.UsePlatformDetect().StartWithClassicDesktopLifetime(Array.Empty<string>());
		}
	}

	internal sealed class DemoApp : Application {
		public override void Initialize() => Styles.Add(new Fluent2Theme());

		public override void OnFrameworkInitializationCompleted() {
			if(ApplicationLifetime is IClassicDesktopStyleApplicationLifetime Bureau) {
				ThemeGsPAvalonia Pack = ThemeGsPAvalonia.Charger(PackDemande ?? CheminPack("Sombre"));
				try {
					string Nom = Path.GetFileNameWithoutExtension(PackDemande ?? CheminPack("Sombre"));
					FenetreAvalonia Fenetre = CreerFenetre(Pack, new OptionsApparence { NomDuTheme = Nom });
					Fenetre.AfficherOmbreArrondieLinux = OmbreArrondie;
					Bureau.MainWindow = Fenetre;
					Bureau.MainWindow.Closed += (_, _) => Pack.Dispose();
				} catch { Pack.Dispose(); throw; }
			}
			base.OnFrameworkInitializationCompleted();
		}

				internal static string CheminPack(string Nom) =>
			Path.Combine(AppContext.BaseDirectory, "Themes", Nom + ".GsP");

		internal static string? PackDemande { get; set; }
		internal static bool OmbreArrondie { get; set; }

		internal static FenetreAvalonia CreerFenetre(ThemeGsPAvalonia? Pack = null, OptionsApparence? Options = null, CoinsArrondisGsP? Coins = null) {
			TemplateApparence Template = new() { Nom = Options?.NomDuTheme ?? "Bleu nuit" };
			Template.DefinirCouleur("Fenetre.Fond", new Couleur(20, 32, 54));
			Template.DefinirCouleur("Fenetre.Texte", new Couleur(242, 245, 255));
			Template.DefinirCouleur("Accent", new Couleur(172, 142, 255, 224));
			MoteurTemplateApparence Moteur = new(Template);

			Couleur Texte = Moteur.TemplateActuel.ObtenirCouleur("Fenetre.Texte");
			Couleur Accent = Moteur.TemplateActuel.ObtenirCouleur("Accent");
			StyleFenetre Style = new() {
				Nom = "GSEVS · Apparence Avalonia",
				Fond = StyleFond.Uni(Moteur.TemplateActuel.ObtenirCouleur("Fenetre.Fond")),
				Bordure = new Bordure(Accent, new Epaisseur(2), new Rayon(10)),
				Rayon = new Rayon(10),
				BarreTitre = new StyleBarreTitre {
					Hauteur = 42, CouleurTitre = Texte,
					Fond = StyleFond.AvecDegrade(Degrade.Lineaire(new Couleur(34, 49, 80), new Couleur(63, 48, 96)))
				}
			};
			StackPanel Panneau = new() { Margin = new Thickness(32), Spacing = 16 };
			Panneau.Children.Add(new TextBlock {
				Text = "Galactic Shrine Apparence", FontSize = 26,
				Foreground = new SolidColorBrush(ConvertisseurStyleAvalonia.VersCouleur(Texte))
			});
			Panneau.Children.Add(new TextBlock {
				Text = $"Moteur commun · Avalonia · {Moteur.TemplateActuel.Nom}", FontSize = 17,
				Foreground = new SolidColorBrush(ConvertisseurStyleAvalonia.VersCouleur(Accent))
			});
			TextBlock Etat = new() {
				Text = "Prêt · thème du moteur commun",
				Foreground = new SolidColorBrush(ConvertisseurStyleAvalonia.VersCouleur(Texte))
			};
			FenetreAvalonia Fenetre = Pack is not null && Coins is { } CoinsChoisis
				? new FenetreAvalonia(Style, Panneau, CoinsChoisis, Pack, Options, ContenuEtat: Etat)
				: new FenetreAvalonia(Style, Panneau, Options, ContenuEtat: Etat, Theme: Pack);
			Fenetre.Width = 540;
			Fenetre.Height = 290;
			Fenetre.Resources = AdaptateurTemplateAvalonia.CreerRessources(Moteur);
			return Fenetre;
		}
	}

	internal sealed class VerificationFenetre : IDisposable {
		private readonly Window _Fenetre = DemoApp.CreerFenetre();

		public VerificationFenetre() {
			_Fenetre.Show();
			if(_Fenetre is not FenetreAvalonia Fenetre || Fenetre.AfficherOmbreArrondieLinux) {
				throw new InvalidOperationException("L’ombre Linux doit être désactivée par défaut.");
			}
			var DecorationsInitiales = Fenetre.WindowDecorations;
			bool Redimensionnable = Fenetre.CanResize;
			Fenetre.AfficherOmbreArrondieLinux = true;
			if(!Fenetre.AfficherOmbreArrondieLinux || Fenetre.CanResize != Redimensionnable || Fenetre.WindowDecorations != DecorationsInitiales) {
				throw new InvalidOperationException("L’ombre ne doit pas modifier les réglages de redimensionnement.");
			}
			Fenetre.AfficherOmbreArrondieLinux = false;
			if(_Fenetre.Content is not Border { Name: "GsCadreFenetre", Child: Grid Zones } Cadre ||
			   Cadre.Background is not SolidColorBrush Fond || Fond.Color != Color.FromRgb(20, 32, 54) ||
			   Cadre.BorderThickness != new Thickness(2) || Cadre.CornerRadius != new CornerRadius(10) ||
			   Cadre.BorderBrush is not SolidColorBrush PinceauBordure || PinceauBordure.Color.A != 224 ||
			   _Fenetre.Resources["Gs.Apparence.Color.Accent"] is not Color Accent || Accent != Color.FromArgb(224, 172, 142, 255) ||
			   Zones.Children.Count != 3 ||
			   Zones.Children[0] is not Border { Name: "GsBarreTitre", Background: LinearGradientBrush, Child: Panel Entete } ||
			   Zones.Children[2] is not Border { Name: "GsBarreEtat", Child: TextBlock Etat } ||
			   !Etat.Text!.StartsWith("Prêt", StringComparison.Ordinal) ||
			   Entete.Children[1] is not TextBlock TexteTitre ||
			   Entete.Children[3] is not StackPanel Commandes || Commandes.Children.Count != 3) {
				throw new InvalidOperationException("Le rendu Avalonia ne correspond pas au style du moteur commun.");
			}
			_Fenetre.Title = "Titre actualisé";
			if(TexteTitre.Text != _Fenetre.Title) {
				throw new InvalidOperationException("La barre de titre ne suit pas la fenêtre.");
			}
			if(Commandes.Children[1] is not Button Agrandir || Agrandir.Name != "GsAgrandirRestaurer") {
				throw new InvalidOperationException("Commande d’agrandissement manquante.");
			}
			Agrandir.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			if(_Fenetre.WindowState != WindowState.Maximized) { throw new InvalidOperationException("Agrandissement non appliqué."); }
			Agrandir.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			if(_Fenetre.WindowState != WindowState.Normal) { throw new InvalidOperationException("Restauration non appliquée."); }

			Button Reduire = (Button)Commandes.Children[0];
			Reduire.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			if(_Fenetre.WindowState != WindowState.Minimized) { throw new InvalidOperationException("Réduction non appliquée."); }
			_Fenetre.WindowState = WindowState.Normal;
			bool Fermee = false;
			_Fenetre.Closed += (_, _) => Fermee = true;
			((Button)Commandes.Children[2]).RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
			if(!Fermee) { throw new InvalidOperationException("Fermeture non appliquée."); }
			Console.WriteLine("OK : cadre, dégradé, titre, état, réduire, agrandir/restaurer et fermer. " + Environment.OSVersion.Platform);
		}

		public void Dispose() => _Fenetre.Close();
	}

	internal static class VerificationPack {
		/**
		 * <summary>
		 *   [EN] Verifies the pack rendering, transparent status bar and resize grip across window states.
		 *   [FR] Vérifie le rendu du pack, la barre d’état transparente et la poignée selon l’état de la fenêtre.
		 * </summary>
		 * <param name="Nom">[EN] Theme pack name.
		 *                   [FR] Nom du pack de thème.</param>
		 * <param name="Type">[EN] Title bar variant.
		 *                    [FR] Variante de barre de titre.</param>
		 * <param name="Rond">[EN] Whether to use rounded corners.
		 *                    [FR] Indique si les coins sont arrondis.</param>
		 * <param name="GripSombre">[EN] Whether to select the dark grip variant.
		 *                          [FR] Indique si la variante sombre de la poignée est sélectionnée.</param>
		 * <param name="Coins">[EN] Optional corners that override the shared setting.
		 *                     [FR] Choix facultatif des coins à la place du réglage commun.</param>
		 **/
		internal static void Verifier(string Nom, int Type, bool Rond, bool GripSombre = false, CoinsArrondisGsP? Coins = null) {
			string Chemin = DemoApp.CheminPack(Nom);
			using ThemeGsPAvalonia Pack = ThemeGsPAvalonia.Charger(Chemin);
			string CheminRemplacement = DemoApp.CheminPack("Lumineux");
			using ThemeGsPAvalonia? PackRemplacement = Coins.HasValue ? ThemeGsPAvalonia.Charger(CheminRemplacement) : null;
			const int MargeDroite = 7;
			const int MargeBas = 9;
			OptionsApparence Options = new() {
				NomDuTheme = Nom, TypeBarreTitre = Type, CoinsArrondis = Rond, UtiliserGripSombre = GripSombre,
				MargeDroiteGripRedimensionnement = MargeDroite, MargeBasGripRedimensionnement = MargeBas,
				PositionBoutonsBarreTitre = Type == 2 ? Cote.Gauche : Cote.Droite,
				PositionIconeBarreTitre = Type == 3 ? Cote.Droite : Cote.Gauche,
				AlignementTitreBarreTitre = Type == 1 ? Alignement.Centre : Type == 2 ? Alignement.Gauche : Alignement.Droite,
				DecalageVerticalTitre = Type == 2 ? -2 : 2
			};
			FenetreAvalonia Fenetre = DemoApp.CreerFenetre(Pack, Options, Coins);
			Fenetre.ImageIconeTitre = new DrawingImage {
				Drawing = new GeometryDrawing { Brush = Brushes.Gold, Geometry = new RectangleGeometry(new Rect(0, 0, 8, 8)) }
			};
			try {
				Fenetre.Show();
				if(Fenetre.Content is not Border { Child: Grid Cadre } || Cadre.Children.Count != 11 ||
				   Cadre.Children[1] is not Border { Background: ImageBrush Titre } ||
				   Cadre.Children[4] is not Border { Background: ImageBrush Fond, Child: Grid Interieur } ||
				   Cadre.Children[3] is not Border { Background: ImageBrush } ||
				   Cadre.Children[6] is not Border { Background: ImageBrush } ||
				   Cadre.Children[9] is not Border { Name: "GsBarreTitre", Child: Panel Entete } ||
				   Cadre.Children[10] is not Border { Name: "GsGripRedimensionnement", Background: ImageBrush { Source: Bitmap ImageGrip } } Grip ||
				   Interieur.Children[1] is not Border { Name: "GsBarreEtat" } ||
				   Entete.Children[3] is not StackPanel Boutons || Boutons.Children.Count != 3 ||
				   Boutons.Children[1] is not Button { Content: Border { Background: ImageBrush Avant } } Agrandir ||
				   Titre.Source is not Bitmap ImageTitre || ImageTitre.PixelSize.Height <= 1 ||
				   Fond.Source is not Bitmap ImageFond || ImageFond.PixelSize.Width <= 1) {
					throw new InvalidOperationException($"Pack {Nom} : habillage incomplet ou image non décodée.");
				}
				using var Trame = Fenetre.CaptureRenderedFrame();
				if(Trame is null || Trame.PixelSize.Width < 280 || Trame.PixelSize.Height < 120) {
					throw new InvalidOperationException($"Pack {Nom} : trame graphique non produite.");
				}
				if(Interieur.Children[1] is not Border { Background: ISolidColorBrush { Color.A: 0 } }) {
					throw new InvalidOperationException($"Pack {Nom} : la barre d’état masque le fond du client.");
				}
				foreach(Control Commande in Boutons.Children) {
					if(Commande is not Button { Presenter: { } Presentateur, Content: Border Sprite } Bouton ||
					   Presentateur.Child != Sprite || Presentateur.BorderThickness != default || Presentateur.BoxShadow.Count != 0 ||
					   Presentateur.Background is not ISolidColorBrush { Color.A: 0 }) {
						throw new InvalidOperationException($"Pack {Nom} : un décor de bouton se superpose au sprite.");
					}
					if(Bouton.TranslatePoint(default, Entete) is not { Y: 3 } || Sprite.TranslatePoint(default, Entete) is not { Y: 3 } ||
					   Bouton.Bounds.Height != Sprite.Bounds.Height || Bouton.Bounds.Width != Sprite.Bounds.Width + 2 ||
					   ToolTip.GetTip(Bouton) is not string { Length: > 0 }) {
						throw new InvalidOperationException($"Pack {Nom} : position, dimensions ou infobulle incorrectes pour {Bouton.Name}.");
					}
					if(Bouton.TranslatePoint(new(Bouton.Bounds.Width / 2, 0.5), Fenetre) is not { } PointClic ||
					   Fenetre.InputHitTest(PointClic) != Presentateur || Fenetre.InputHitTest(PointClic - new Vector(0, 1)) == Presentateur) {
						throw new InvalidOperationException($"Pack {Nom} : la zone cliquable ne suit pas le sprite de {Bouton.Name}.");
					}
				}
				VerifierEtatsBoutons(Fenetre, Boutons);
				VerifierTitre(Fenetre, Entete, Boutons, Options, ImageFond);
				using var Paquet = new PaquetGsP();
				Paquet.Ouvrir(Chemin);
				CoinsArrondisGsP Attendus = Coins ?? (Rond ? CoinsArrondisGsP.Tous : CoinsArrondisGsP.Aucun);
				VerifierCoins(Paquet, Cadre, Type, Attendus);
				string Ressource = GripSombre ? "GripDeRedimensionnementSombre.png" : "GripDeRedimensionnement.png";
				if(!Grip.IsVisible || Grip.Bounds.Size != ImageGrip.Size ||
				   Cadre.Bounds.Width - Grip.Bounds.Right != MargeDroite || Cadre.Bounds.Height - Grip.Bounds.Bottom != MargeBas ||
				   !CorrespondAuPack(Paquet, $"Controleur/{Ressource}", ImageGrip)) {
					throw new InvalidOperationException($"Pack {Nom} : la poignée d’origine ou sa position intérieure est incorrecte.");
				}
				Fenetre.CanResize = false;
				if(Grip.IsVisible) { throw new InvalidOperationException("Poignée affichée sur une fenêtre non redimensionnable."); }
				Fenetre.CanResize = true;
				if(!Grip.IsVisible) { throw new InvalidOperationException("Poignée absente après réactivation du redimensionnement."); }
				Agrandir.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				if(Fenetre.WindowState != WindowState.Maximized || Grip.IsVisible ||
				   Agrandir.Content is not Border { Background: ImageBrush Apres } ||
				   ReferenceEquals(Avant.Source, Apres.Source)) {
					throw new InvalidOperationException($"Pack {Nom} : poignée visible ou sprite de restauration manquant en mode maximisé.");
				}
				VerifierCoins(Paquet, Cadre, Type, CoinsArrondisGsP.Aucun);
				Agrandir.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
				if(Fenetre.WindowState != WindowState.Normal || !Grip.IsVisible) {
					throw new InvalidOperationException("Restauration non appliquée ou poignée absente après restauration.");
				}
				VerifierCoins(Paquet, Cadre, Type, Attendus);
				Console.WriteLine($"OK : {Nom}.GsP type {Type}, placement de la barre de titre, coins {Attendus} puis carrés et restaurés, barre d’état transparente et poignée d’origine.");
				if(PackRemplacement is not null) {
					using PaquetGsP Remplacement = new();
					Remplacement.Ouvrir(CheminRemplacement);
					Agrandir.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
					Fenetre.AppliquerTheme(PackRemplacement);
					VerifierCoins(Remplacement, Cadre, Type, CoinsArrondisGsP.Aucun);
					if(Fenetre.WindowState != WindowState.Maximized || Grip.IsVisible ||
					   Cadre.Children[4] is not Border { Child: Grid NouveauContenu, Background: ImageBrush { Source: Bitmap NouveauFond } } ||
					   NouveauContenu != Interieur || !CorrespondAuPack(Remplacement, "Fenetre/Fonds.png", NouveauFond) ||
					   Agrandir.Content is not Border { Background: ImageBrush { Source: Bitmap NouveauSprite } } ||
					   !CorrespondAuPack(Remplacement, "Controleur/EcranNormal.png", NouveauSprite)) {
						throw new InvalidOperationException("Le changement de thème à chaud n’a pas conservé le contenu ou l’état maximisé.");
					}

					Agrandir.RaiseEvent(new RoutedEventArgs(Button.ClickEvent));
					VerifierCoins(Remplacement, Cadre, Type, Attendus);
					if(Fenetre.WindowState != WindowState.Normal || !Grip.IsVisible ||
					   Grip.Background is not ImageBrush { Source: Bitmap NouvellePoignee } ||
					   !CorrespondAuPack(Remplacement, $"Controleur/{Ressource}", NouvellePoignee)) {
						throw new InvalidOperationException("La restauration après changement de thème n’a pas rétabli la poignée.");
					}
					Console.WriteLine("OK : changement de thème à chaud, contenu conservé et coins mixtes restaurés.");
				}
			} finally {
				Fenetre.Close();
			}
		}

		/**
		 * <summary>
		 *   [EN] Verifies visible title bar positions and preserves space between controls.
		 *   [FR] Vérifie les positions visibles de la barre de titre et l’espace entre les contrôles.
		 * </summary>
		 **/
		private static void VerifierEtatsBoutons(FenetreAvalonia Fenetre, StackPanel Boutons) {
			static RelativeRect Fragment(Button Bouton) =>
				((ImageBrush)((Border)Bouton.Content!).Background!).SourceRect;

			global::Avalonia.Point HorsBoutons = new(25, 100);
			foreach(Control Enfant in Boutons.Children) {
				if(Enfant is not Button Bouton ||
				   Bouton.TranslatePoint(new(Bouton.Bounds.Width / 2, Bouton.Bounds.Height / 2), Fenetre) is not { } SurBouton) {
					throw new InvalidOperationException("Bouton de titre introuvable pour le test d’état.");
				}
				Fenetre.MouseMove(HorsBoutons, RawInputModifiers.None);
				RelativeRect Normal = Fragment(Bouton);
				Fenetre.MouseMove(SurBouton, RawInputModifiers.None);
				RelativeRect Survol = Fragment(Bouton);
				Fenetre.MouseDown(SurBouton, MouseButton.Left, RawInputModifiers.None);
				if(!Bouton.IsPressed || Survol.Equals(Normal) || !Fragment(Bouton).Equals(Survol)) {
					throw new InvalidOperationException($"{Bouton.Name} : le clic actif doit utiliser l’image de survol.");
				}
				Fenetre.MouseMove(HorsBoutons, RawInputModifiers.LeftMouseButton);
				Fenetre.MouseUp(HorsBoutons, MouseButton.Left, RawInputModifiers.None);
				if(!Fragment(Bouton).Equals(Normal)) {
					throw new InvalidOperationException($"{Bouton.Name} : l’état normal ne revient pas après l’appui.");
				}
				Boutons.IsEnabled = false;
				RelativeRect Inactif = Fragment(Bouton);
				if(Bouton.IsEffectivelyEnabled || Inactif.Equals(Normal) || Inactif.Equals(Survol)) {
					throw new InvalidOperationException($"{Bouton.Name} : l’image grise doit être réservée à l’état désactivé.");
				}
				Boutons.IsEnabled = true;
				if(!Fragment(Bouton).Equals(Normal)) {
					throw new InvalidOperationException($"{Bouton.Name} : l’état normal ne revient pas après réactivation.");
				}
			}
			Console.WriteLine("OK : boutons au repos, survol, appui identique au survol et gris réservé aux boutons désactivés.");
		}

		private static void VerifierTitre(FenetreAvalonia Fenetre, Panel Entete, StackPanel Boutons, OptionsApparence Options, Bitmap ImageTest) {
			if(Entete.Bounds.Width != Fenetre.ClientSize.Width ||
			   Entete.Children[1] is not TextBlock Texte || Entete.Children[2] is not Image { IsVisible: true } Icone ||
			   Icone.Source != Fenetre.ImageIconeTitre || Icone.Bounds.Size != new Size(Options.TailleIconeTitre, Options.TailleIconeTitre)) {
				throw new InvalidOperationException("La barre de titre ou son icône n’occupe pas l’espace attendu.");
			}

			bool BoutonsAGauche = Options.PositionBoutonsBarreTitre == Cote.Gauche;
			double Largeur = Entete.Bounds.Width;
			double MargeBoutons = BoutonsAGauche ? Boutons.Bounds.Left : Largeur - Boutons.Bounds.Right;
			double MargeAttendue = BoutonsAGauche ? Options.MargeGaucheBoutons : Options.MargeDroiteBoutons;
			if(MargeBoutons != MargeAttendue || Boutons.Bounds.Top != Options.MargeHautBoutons) {
				throw new InvalidOperationException("Côté ou marge des boutons incorrecte.");
			}

			bool IconeAGauche = Options.PositionIconeBarreTitre == Cote.Gauche;
			double Ecart = Options.EspacementBoutons + 4;
			double XIcone = (IconeAGauche, BoutonsAGauche) switch {
				(true, true) => Math.Max(Options.MargeGaucheIconeTitre, Boutons.Bounds.Right + Ecart),
				(false, false) => Math.Min(Largeur - Options.MargeDroiteIconeTitre, Boutons.Bounds.Left - Ecart) - Icone.Bounds.Width,
				(true, false) => Options.MargeGaucheIconeTitre,
				_ => Largeur - Options.MargeDroiteIconeTitre - Icone.Bounds.Width
			};
			double CentreVertical = Entete.Bounds.Height / 2 + Options.DecalageVerticalTitre;
			if(Icone.Bounds.Left != XIcone || Math.Abs(Icone.Bounds.Center.Y - CentreVertical) > 0.5 ||
			   Math.Abs(Texte.Bounds.Center.Y - CentreVertical) > 0.5) {
				throw new InvalidOperationException("Côté de l’icône ou décalage vertical du titre et de l’icône incorrect.");
			}

			bool TitreAligne = Options.AlignementTitreBarreTitre switch {
				Alignement.Gauche => Texte.TextAlignment == TextAlignment.Left && Texte.Bounds.Left >= Icone.Bounds.Right,
				Alignement.Droite => Texte.TextAlignment == TextAlignment.Right && Texte.Bounds.Right <= Icone.Bounds.Left,
				_ => Texte.TextAlignment == TextAlignment.Center && Texte.Bounds.Center.X == Largeur / 2
			};
			if(!TitreAligne || (BoutonsAGauche ? Texte.Bounds.Left < Boutons.Bounds.Right : Texte.Bounds.Right > Boutons.Bounds.Left)) {
				throw new InvalidOperationException("Mauvais alignement du titre ou chevauchement avec les boutons.");
			}

			WindowIcon IconeFenetre = new(ImageTest);
			Fenetre.Icon = IconeFenetre;
			if(Icone.Source != Fenetre.ImageIconeTitre) {
				throw new InvalidOperationException("L’image de titre explicite a perdu sa priorité sur l’icône de fenêtre.");
			}
			// [EN] Headless can return an icon whose Save method emits no data.
			// [FR] Hors écran, le chargeur peut fournir une icône dont Save n’écrit aucun octet.
			using MemoryStream DonneesIcone = new();
			IconeFenetre.Save(DonneesIcone);
			Fenetre.ImageIconeTitre = null;
			if(DonneesIcone.Length == 0) {
				if(Icone.IsVisible || Icone.Source is not null) {
					throw new InvalidOperationException("Une icône vide occupe la barre de titre.");
				}
			} else if(!Icone.IsVisible || Icone.Source is not Bitmap ImageDeRepli || ImageDeRepli.PixelSize != ImageTest.PixelSize) {
				throw new InvalidOperationException("L’icône de fenêtre ne remplace pas l’image de titre quand celle-ci est retirée.");
			}
			Fenetre.Icon = null;
			if(Icone.IsVisible || Icone.Source is not null) {
				throw new InvalidOperationException("Une icône reste affichée après le retrait des deux sources.");
			}
		}

		/**
		 * <summary>
		 *   [EN] Compares all four rendered corner sources with the expected images in the pack.
		 *   [FR] Compare les sources des quatre coins aux images attendues dans le pack.
		 * </summary>
		 **/
		private static void VerifierCoins(PaquetGsP Paquet, Grid Cadre, int Type, CoinsArrondisGsP Coins) {
			(int Index, CoinsArrondisGsP Coin, string Dossier, string Fichier)[] Ressources = [
				(0, CoinsArrondisGsP.HautGauche, "BarreTitre", $"BordureGaucheBarreTitreType{Type}.png"),
				(2, CoinsArrondisGsP.HautDroite, "BarreTitre", $"BordureDroiteBarreTitreType{Type}.png"),
				(6, CoinsArrondisGsP.BasGauche, "Fenetre", "BordureBasGauche.png"),
				(8, CoinsArrondisGsP.BasDroite, "Fenetre", "BordureBasDroite.png")
			];
			foreach(var (Index, Coin, Dossier, Fichier) in Ressources) {
				string Forme = Coins.HasFlag(Coin) ? "Arrondi" : "Carre";
				if(Cadre.Children[Index] is not Border { Background: ImageBrush { Source: Bitmap Image } } ||
				   !CorrespondAuPack(Paquet, $"{Dossier}/{Forme}/{Fichier}", Image)) {
					throw new InvalidOperationException($"Image de coin incorrecte : {Coin}, {Forme} attendu.");
				}
			}
		}

		/**
		 * <summary>
		 *   [EN] Compares the decoded image with its original pack resource.
		 *   [FR] Compare l’image décodée à sa ressource d’origine dans le pack.
		 * </summary>
		 **/
		private static bool CorrespondAuPack(PaquetGsP Paquet, string Ressource, Bitmap Image) {
			using MemoryStream Original = new(Paquet.Lire(Ressource), writable: false);
			using Bitmap Attendue = new(Original);
			using MemoryStream PngAttendu = new();
			using MemoryStream PngAffiche = new();
			Attendue.Save(PngAttendu, PngBitmapEncoderOptions.Default);
			Image.Save(PngAffiche, PngBitmapEncoderOptions.Default);
			return PngAttendu.ToArray().AsSpan().SequenceEqual(PngAffiche.ToArray());
		}
	}

}
