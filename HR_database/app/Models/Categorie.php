<?php

namespace App\Models;

use Illuminate\Database\Eloquent\Factories\HasFactory;
use Illuminate\Database\Eloquent\Model;

class Categorie extends Model
{
    use HasFactory;

    protected $primaryKey = 'cat_id';  // on définit le nom de la clé primaire
    protected $fillable = ['cat_nom', 'cat_description']; // on définit les colonnes de la table

    public static function getCategories($keyword = null) {
        //cette méthode permet de récupérer toutes les catégories par rapport à un mot clé saisit par l'utilisateur
        if (empty($keyword)) {
            return self::all();
        }
        //on utilise la méthode where pour chercher le mot clé dans les colonnes de la table
        return self::where('cat_nom', 'like', "%" . $keyword . "%")
                ->orWhere('cat_description', 'like', "%" . $keyword . "%")
                ->get();
    }

    public static function getCategorie($id) {
        //cette méthode permet de récupérer une catégorie par son id
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer la catégorie par son id
        return self::find($id);
    }

    public static function createCategorie($data) {
        //cette méthode permet de créer une catégorie
        //les champs fournis dans le tableau $data sont insérés dans la table
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode create pour insérer les données dans la table
        return self::create($data);
    }

    public static function updateCategorie($id, $data) {
        //cette méthode permet de mettre à jour une catégorie
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer la catégorie par son id
        //puis on utilise la méthode update pour mettre à jour les données
        $categorie = self::find($id);
        if ($categorie) {
            $categorie->update($data);
            return $categorie;
        }
        return null;
    }

    public static function deleteCategorie($id) {
        //cette méthode permet de supprimer une catégorie
        //on utilise self pour faire référence à la classe en cours
        //puis on utilise la méthode find pour récupérer la catégorie par son id
        //puis on utilise la méthode delete pour supprimer la catégorie
        $categorie = self::find($id);
        if ($categorie) {
            $categorie->delete();
            return true;
        }
        return false;
    }
}

