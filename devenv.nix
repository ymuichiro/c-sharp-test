{ pkgs, lib, config, inputs, ... }:

{
  dotenv.disableHint = true;

  # https://devenv.sh/packages/
  packages = [ 
    pkgs.git
    pkgs.jq
  ];

  # https://devenv.sh/languages/
  languages.dotnet.enable = true;
  languages.dotnet.package = pkgs.dotnet-sdk_9;

}