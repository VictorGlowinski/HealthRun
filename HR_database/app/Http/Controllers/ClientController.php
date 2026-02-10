<?php

namespace App\Http\Controllers;

use Illuminate\Http\Request;
use App\Models\Client;

class ClientController extends Controller
{
    public function index(Request $request)
    {
        // cette méthode permet de récupérer la liste des clients et appel la méthode getClients
        // de la classe Client
        $keyword = $request->input('keyword'); 

        $clients = Client::getClients($keyword);
        return response()->json($clients);
    }

    public function store(Request $request)
    {
        // cette méthode permet de créer un client et appel la méthode createClient
        $client = Client::createClient($request->all());
        return response()->json($client, 201);
    }

    public function show($id)
    {
        // cette méthode permet de récupérer un client par son id et appel la méthode getClient
        $client = Client::getClient($id);
        if ($client) {
            return response()->json($client);
        } else {
            return response()->json(['message' => 'Client not found'], 404);
        }
    }

    public function update(Request $request, $id)
    {
        // cette méthode permet de mettre à jour un client et appel la méthode updateClient
        $client = Client::updateClient($id, $request->all());
        if ($client) {
            return response()->json($client);
        } else {
            return response()->json(['message' => 'Client not found'], 404);
        }
    }

    public function destroy($id)
    {
        // cette méthode permet de supprimer un client et appel la méthode deleteClient
        $success = Client::deleteClient($id);
        if ($success) {
            return response()->json(['message' => 'Client deleted']);
        } else {
            return response()->json(['message' => 'Client not found'], 404);
        }
    }
}
