using System;
using System.Linq;
using System.Reflection;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Controls.Chrome;
using Avalonia.Media;
using Avalonia.Styling;
using Avalonia.VisualTree;
using GalacticShrine.Apparence.Avalonia.Themes;
using GalacticShrine.Apparence.Fenetres;

namespace GalacticShrine.Apparence.Demo.Avalonia {

	internal static class VerificationCadreLinux {
		internal static void Verifier(string Nom) {
			const BindingFlags Interne = BindingFlags.Instance | BindingFlags.NonPublic;
			const CoinsArrondisGsP Coins = CoinsArrondisGsP.HautGauche | CoinsArrondisGsP.BasDroite;
			using ThemeGsPAvalonia Pack = ThemeGsPAvalonia.Charger(DemoApp.CheminPack(Nom));
			FenetreAvalonia Fenetre = DemoApp.CreerFenetre(Pack, Coins: Coins);
			Fenetre.RequestedThemeVariant = Nom == "Sombre" ? ThemeVariant.Dark : ThemeVariant.Light;

			// [EN] Headless has no X11 platform. Supply its decoration parts to Avalonia’s own host.
			// [FR] Le mode hors écran n’a pas de plateforme X11. Fournit ses éléments de cadre à l’hôte Avalonia.
			FieldInfo ChampCadre = typeof(FenetreAvalonia).GetField("_CadreDecoreLinux", Interne)!;
			object Cadre = Activator.CreateInstance(ChampCadre.FieldType, Interne, null, [Fenetre, Coins], null)!;
			ChampCadre.SetValue(Fenetre, Cadre);
			Fenetre.WindowDecorationsTheme = (ControlTheme)Cadre.GetType().GetMethod("CreerTheme", Interne)!.Invoke(Cadre, null)!;
			Visual Hote = (Visual)typeof(TopLevel).GetProperty("TopLevelHost", Interne)!.GetValue(Fenetre)!;
			MethodInfo Appliquer = Hote.GetType().GetMethod("UpdateDrawnDecorations", Interne)!;
			PropertyInfo CadreDessine = Hote.GetType().GetProperty("Decorations", Interne)!;
			Type TypeElements = Nullable.GetUnderlyingType(Appliquer.GetParameters()[0].ParameterType)!;
			object ElementsNormaux = Enum.Parse(TypeElements, "Border, Shadow, ResizeGrips");
			object ElementsMaximises = Enum.Parse(TypeElements, "None");

			Border AppliquerEtVerifier(WindowState Etat, object Elements, bool OmbreAttendue) {
				Fenetre.WindowState = Etat;
				Appliquer.Invoke(Hote, [Elements, Etat, Fenetre.WindowDecorationsTheme]);
				WindowDrawnDecorations Decorations = (WindowDrawnDecorations)CadreDessine.GetValue(Hote)!;
				if(Decorations.Content is not { Underlay: Border Support, Overlay: null } || Support.IsHitTestVisible) {
					throw new InvalidOperationException($"{Nom} : le support de l’ombre du cadre X11 est absent ou intercepte les clics.");
				}
				Visual ZonesRedimensionnement = Hote.GetVisualChildren().Single(Visuel => Visuel.GetType().Name == "ResizeGripLayer");
				Thickness EpaisseurZones = (Thickness)ZonesRedimensionnement.GetType().GetProperty("GripThickness", Interne)!.GetValue(ZonesRedimensionnement)!;
				bool Normal = Etat == WindowState.Normal;
				if(Decorations.FrameThickness != new Thickness(Normal ? 1 : 0) ||
				   Decorations.ShadowThickness != new Thickness(Normal ? 8 : 0) ||
				   Support.Margin != Decorations.ShadowThickness || Support.IsVisible != Normal ||
				   EpaisseurZones != new Thickness(Normal ? 9 : 0) || ZonesRedimensionnement.IsVisible != Normal) {
					throw new InvalidOperationException($"{Nom} : la géométrie du cadre X11 a changé ({Etat}).");
				}
				VerifierPeinture(Support, OmbreAttendue);
				return Support;
			}

			try {
				Fenetre.Show();
				Border Support = AppliquerEtVerifier(WindowState.Normal, ElementsNormaux, false);
				Fenetre.AfficherOmbreArrondieLinux = true;
				VerifierPeinture(Support, true);
				typeof(WindowBase).GetMethod("HandleDeactivated", Interne)!.Invoke(Fenetre, null);
				if(Fenetre.IsActive) { throw new InvalidOperationException("Désactivation hors écran non appliquée."); }
				VerifierPeinture(Support, true);
				typeof(WindowBase).GetMethod("HandleActivated", Interne)!.Invoke(Fenetre, null);
				if(!Fenetre.IsActive) { throw new InvalidOperationException("Activation hors écran non appliquée."); }
				VerifierPeinture(Support, true);
				AppliquerEtVerifier(WindowState.Maximized, ElementsMaximises, false);
				Support = AppliquerEtVerifier(WindowState.Normal, ElementsNormaux, true);
				Fenetre.AfficherOmbreArrondieLinux = false;
				VerifierPeinture(Support, false);
			} finally { Fenetre.Close(); }

			Console.WriteLine($"OK : {Nom}, cadre Avalonia sans trait, ombre facultative, activation et restauration hors écran.");
		}

		private static void VerifierPeinture(Border Support, bool OmbreAttendue) {
			if(Support.BorderThickness != default || Support.BorderBrush is not ISolidColorBrush { Color.A: 0 } ||
			   Support.Background is not ISolidColorBrush { Color.A: 0 } ||
			   (Support.BoxShadow.Count > 0) != OmbreAttendue ||
			   Support.CornerRadius != (OmbreAttendue ? new CornerRadius(7, 0, 7, 0) : default)) {
				throw new InvalidOperationException("Le support X11 dessine un trait ou une ombre inattendue.");
			}
		}
	}
}
