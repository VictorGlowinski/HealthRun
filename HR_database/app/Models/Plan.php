<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Plan extends Model
{
    use HasFactory;
    protected $primaryKey = 'pla_id'; // on définit le nom de la clé primaire
    protected $fillable = ['pla_nom', 'pla_debut', 'pla_fin', 'pla_prix','pla_cli_id', 'pla_ent_id']; // on définit les colonnes de la table

    public static function getPlan($id){
        //cette méthode permet de récupérer un plan par son id
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le plan par son id
        return self::find($id);
    }
    public static function getPlans($keyword){
        //cette méthode permet de récupérer tous les plans par rapport à un mot clé saisit par l'utilisateur
        //si le mot clé est vide, on retourne tous les plans
        if (empty($keyword)) {
            return self::all();
        }
        //on utilise la méthode where pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode orWhere pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode select pour sélectionner les colonnes de la table
        //on utilise la méthode join pour joindre la table clients à la table plans
        return self::join('clients', 'plans.pla_cli_id', '=', 'clients.cli_id')
                ->join('entraineurs', 'plans.pla_ent_id', '=', 'entraineurs.ent_id')
                ->where('pla_nom', 'like', "%" . $keyword . "%")
                ->orWhere('pla_debut', 'like', "%" . $keyword . "%")
                ->orWhere('pla_fin', 'like', "%" . $keyword . "%")
                ->orWhere('pla_prix', 'like', "%" . $keyword . "%")
                ->orWhere('clients.cli_nom', 'like', "%" . $keyword . "%")
                ->orWhere('clients.cli_prenom', 'like', "%" . $keyword . "%")
                ->orWhere('entraineurs.ent_nom', 'like', "%" . $keyword . "%")
                ->orWhere('entraineurs.ent_prenom', 'like', "%" . $keyword . "%")
                ->select('plans.*', 'clients.cli_nom as client_nom', 'clients.cli_prenom as client_prenom',
                 'entraineurs.ent_nom as entraineur_nom', 'entraineurs.ent_prenom as entraineur_prenom')
                ->get();
    }


    public static function createPlan($data){
        //cette méthode permet de créer un plan
        //les champs fournis dans le tableau $data sont insérés dans la table
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode create pour insérer les données dans la table
        return self::create($data);
    }
    public static function updatePlan($id, $data){
        //cette méthode permet de mettre à jour un plan
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le plan par son id
        //puis on utilise la méthode update pour mettre à jour les données
        $plan = self::find($id);
        if($plan){
            $plan->update($data);
            return $plan;
        }
        return null;
    }
    public static function deletePlan($id){
        //cette méthode permet de supprimer un plan
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer le plan par son id
        //puis on utilise la méthode delete pour supprimer le plan
        $plan = self::find($id);
        if($plan){
            $plan->delete();
            return true;
        }
        return false;
    }
    
}
