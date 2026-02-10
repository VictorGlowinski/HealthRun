<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Objectif extends Model
{
    use HasFactory;
    protected $primaryKey = 'obj_id'; // on définit le nom de la clé primaire
    protected $fillable = [ 'obj_description', 'obj_debut', 'obj_fin', 'obj_statut','obj_cli_id']; // on définit les colonnes de la table

    public static function getObjectif($id){
        //cette méthode permet de récupérer un objectif par son id
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer l'objectif par son id
        return self::find($id);
    }
    public static function getObjectifs($keyword){
        //cette méthode permet de récupérer tous les objectifs par rapport à un mot clé saisit par l'utilisateur
        //si le mot clé est vide, on retourne tous les objectifs
        if (empty($keyword)) {
            return self::all();
        }
        //on utilise la méthode where pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode orWhere pour chercher le mot clé dans les colonnes de la table
        //on utilise la méthode select pour sélectionner les colonnes de la table
        //on utilise la méthode join pour joindre la table clients à la table objectifs
        return self::join('clients', 'objectifs.obj_cli_id', '=', 'clients.cli_id')
                ->where('obj_description', 'like', "%" . $keyword . "%")
                ->orWhere('obj_date_debut', 'like', "%" . $keyword . "%")
                ->orWhere('obj_date_fin', 'like', "%" . $keyword . "%")
                ->orWhere('obj_statut', 'like', "%" . $keyword . "%")
                ->orWhere('clients.cli_nom', 'like', "%" . $keyword . "%")
                ->orWhere('clients.cli_prenom', 'like', "%" . $keyword . "%")
                ->select('objectifs.*', 'clients.cli_nom as client_nom', 'clients.cli_prenom as client_prenom')
                ->get();
    }
    public static function createObjectif($data){
        return self::create($data);
    }
    public static function updateObjectif($id, $data){
        $objectif = self::find($id);
        if($objectif){
            $objectif->update($data);
            return $objectif;
        }
        return null;
    }
    public static function deleteObjectif($id){
        $objectif = self::find($id);
        if($objectif){
            $objectif->delete();
            return true;
        }
        return false;
    }
}
