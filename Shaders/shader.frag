#version 330 core
out vec4 FragColor;

in vec2 TexCoords;
in vec3 Normal;
in vec3 FragPos;

uniform sampler2D texture_diffuse0;
uniform sampler2D texture_diffuse1;
uniform sampler2D texture_diffuse2;
uniform sampler2D texture_specular0;
uniform sampler2D texture_specular1;
uniform vec3 viewPos;

struct PointLight {
    vec3 position;
    vec3 ambient;
    vec3 diffuse;
    vec3 specular;
};

uniform PointLight light;

vec3 CalculatePointLight(PointLight light, vec3 normal, vec3 fragPos, vec3 viewDir){
    vec3 ambient = light.ambient * texture(texture_diffuse0, TexCoords).rgb;

    vec3 lightDir = normalize(light.position - fragPos);
    float diff = max(dot(normal,lightDir), 0.0);
    vec3 diffuse = light.diffuse * diff * texture(texture_diffuse0, TexCoords).rgb;

    vec3 reflectDir = reflect(-lightDir,normal);
    float spec = pow(max(dot(viewDir, reflectDir),0.0),32);
    vec3 specular = light.specular * spec;

    return ambient + diffuse + specular;
}

void main(){
    vec3 normal = normalize(Normal);
    vec3 viewDir = normalize(viewPos - FragPos);

    PointLight currentLigt = light;
    currentLigt.diffuse = vec3(0.8);
    currentLigt.specular = vec3(1.0);

    vec3 result = CalculatePointLight(currentLigt, normal, FragPos, viewDir);

    // FragColor = texture(texture_diffuse0,TexCoords);
    FragColor = vec4(result,1.0);
}
