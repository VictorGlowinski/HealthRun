<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Paiement extends Model
{
    use HasFactory;
    protected $primaryKey = 'pai_id'; // on définit le nom de la clé primaire
    protected $fillable = ['pai_date', 'pai_montant', 'pai_statut', 'pai_cli_id', 'pai_ent_id']; // on définit les colonnes de la table

    public static function getPaiement($id){
        //cette méthode permet de récupérer un paiement par son id
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le paiement par son id
        return self::find($id);
    }
    public static function getPaiements($keyword){
        //cette méthode permet de récupérer tous les paiements par rapport à un mot clé saisit par l'utilisateur
        //si le mot clé est vide, on retourne tous les paiements
        if (empty($keyword)) {
            return self::all();
        }

        //on utilise la méthode where pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode orWhere pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode select pour sélectionner les colonnes de la table
        //on utilise la méthode join pour joindre la table clients à la table paiements
        return self::join('clients', 'paiements.pai_cli_id', '=', 'clients.cli_id')
                ->join('entraineurs', 'paiements.pai_ent_id', '=', 'entraineurs.ent_id')
                ->where('pai_date', 'like', "%" . $keyword . "%")
                ->orWhere('pai_somme', 'like', "%" . $keyword . "%")
                ->orWhere('pai_statut', 'like', "%" . $keyword . "%")
                ->orWhere('clients.cli_nom', 'like', "%" . $keyword . "%")
                ->orWhere('clients.cli_prenom', 'like', "%" . $keyword . "%")
                ->orWhere('entraineurs.ent_nom', 'like', "%" . $keyword . "%")
                ->orWhere('entraineurs.ent_prenom', 'like', "%" . $keyword . "%")
                ->select('paiements.*', 'clients.cli_nom as client_nom', 'clients.cli_prenom as client_prenom',
                 'entraineurs.ent_nom as entraineur_nom', 'entraineurs.ent_prenom as entraineur_prenom')
                ->get();
    }
    public static function createPaiement($data){
        //cette méthode permet de créer un paiement
        //les champs fournis dans le tableau $data sont insérés dans la table
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode create pour insérer les données dans la table
        return self::create($data);
    }
    public static function updatePaiement($id, $data){
        //cette méthode permet de mettre à jour un paiement
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le paiement par son id
        //puis on utilise la méthode update pour mettre à jour les données
        $paiement = self::find($id);
        if($paiement){
            $paiement->update($data);
            return $paiement;
        }
        return null;
    }
    public static function deletePaiement($id){
        //cette méthode permet de supprimer un paiement
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le paiement par son id
        //puis on utilise la méthode delete pour supprimer le paiement
        $paiement = self::find($id);
        if($paiement){
            $paiement->delete();
            return true;
        }
        return false;
    }
}
