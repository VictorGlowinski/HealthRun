<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\Categorie;

class CategorieController extends Controller
{
    public function index(Request $request)
    {
        // cette méthode permet de récupérer la liste des catégories et appel la méthode getCategories
        // de la classe Categorie 
        $keyword = $request->input('keyword'); 
        $categories = Categorie::getCategories($keyword);
        return response()->json($categories);
    }

    public function store(Request $request)
    {
        // cette méthode permet de créer une catégorie et appel la méthode createCategorie
        $categorie = Categorie::createCategorie($request->all());
        return response()->json($categorie, 201);
    }

    public function show($id)
    {
        // cette méthode permet de récupérer une catégorie par son id et appel la méthode getCategorie
        $categorie = Categorie::getCategorie($id);
        if ($categorie) {
            return response()->json($categorie);
        } else {
            return response()->json(['message' => 'Categorie not found'], 404);
        }
    }

    public function update(Request $request, $id)
    {
        // cette méthode permet de mettre à jour une catégorie et appel la méthode updateCategorie
        $categorie = Categorie::updateCategorie($id, $request->all());
        if ($categorie) {
            return response()->json($categorie);
        } else {
            return response()->json(['message' => 'Categorie not found'], 404);
        }
    }

    public function destroy($id)
    {
        // cette méthode permet de supprimer une catégorie et appel la méthode deleteCategorie
        $success = Categorie::deleteCategorie($id);
        if ($success) {
            return response()->json(['message' => 'Categorie deleted']);
        } else {
            return response()->json(['message' => 'Categorie not found'], 404);
        }
    }
}

